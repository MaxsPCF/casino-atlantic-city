using ControlService.Application.UseCases.Commands;
using ControlService.Domain.Interfaces;
using ControlService.Infrastructure.Data;
using ControlService.Infrastructure.Messaging;
using ControlService.Infrastructure.Repositories;
using ControlService.Infrastructure.Storage;
using ControlService.API.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.RateLimiting;
using System.Text;
using System.Threading.RateLimiting;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddSingleton<DbConnectionFactory>();

// Repositories
builder.Services.AddScoped<ICargaArchivoRepository, CargaArchivoRepository>();

// Messaging
builder.Services.AddSingleton<IRabbitMQPublisher, RabbitMQPublisher>();

// Storage — plain HttpClient, retry is handled inside SeaweedFSService
builder.Services.AddHttpClient<ISeaweedFSService, SeaweedFSService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UploadFileCommand).Assembly));

// JWT Validation
var jwtSecret = builder.Configuration["Jwt:Secret"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer          = true,
            ValidIssuer             = builder.Configuration["Jwt:Issuer"],
            ValidateAudience        = true,
            ValidAudience           = builder.Configuration["Jwt:Audience"],
            ValidateLifetime        = true,
            ClockSkew               = TimeSpan.Zero
        };
    });

// Rate Limiting
builder.Services.AddRateLimiter(opt =>
{
    opt.AddFixedWindowLimiter("upload", limiterOpt =>
    {
        limiterOpt.PermitLimit             = 5;
        limiterOpt.Window                  = TimeSpan.FromMinutes(1);
        limiterOpt.QueueProcessingOrder    = QueueProcessingOrder.OldestFirst;
        limiterOpt.QueueLimit              = 2;
    });
    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
