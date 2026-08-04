using Serilog;
using NotificationService.API.Infrastructure.Data;
using NotificationService.API.Domain.Interfaces;
using NotificationService.API.Infrastructure.Repository;
using NotificationService.API.Infrastructure.Service;
using NotificationService.API.Infrastructure.Messaging;
using NotificationService.API.Application.Handlers;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddSingleton<NotifDbFactory>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IMailService, MailKitService>();
builder.Services.AddSingleton<IRabbitMQNotifConsumer, RabbitMQNotifConsumer>();
builder.Services.AddScoped<NotificationHandler>();
builder.Services.AddHostedService<NotificationWorker>();

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "NotificationService" }));
app.Run();
