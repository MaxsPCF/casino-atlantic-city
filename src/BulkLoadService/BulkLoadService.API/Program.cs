using BulkLoadService.Application.Handlers;
using BulkLoadService.Infrastructure.Data;
using BulkLoadService.Infrastructure.Excel;
using BulkLoadService.Infrastructure.Messaging;
using BulkLoadService.Infrastructure.Repositories;
using BulkLoadService.Infrastructure.Storage;
using Serilog;
using BulkLoadService.Domain.Interfaces;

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

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<IBulkLoadRepository, BulkLoadRepository>();
builder.Services.AddScoped<IExcelProcessor, ExcelProcessor>();
builder.Services.AddHttpClient<ISeaweedFSDownloader, SeaweedFSDownloader>();
builder.Services.AddSingleton<IRabbitMQBulkConsumer, RabbitMQBulkConsumer>();
builder.Services.AddSingleton<IRabbitMQNotificationPublisher, RabbitMQNotificationPublisher>();
builder.Services.AddScoped<BulkLoadHandler>();

// Hosted service — RabbitMQ consumer
builder.Services.AddHostedService<BulkLoadWorker>();

var app = builder.Build();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "BulkLoadService" }));
app.Run();
