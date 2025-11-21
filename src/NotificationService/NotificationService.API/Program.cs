using EventBus;
using EventBus.Events;
using NotificationService.API.EventHandlers;
using NotificationService.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IEmailService, SESEmailService>();
builder.Services.AddSingleton<ISmsService, TwilioSmsService>();
builder.Services.AddScoped<LicenseEventHandler>();

builder.Services.AddSingleton<IEventBus>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<RabbitMQEventBus>>();
    return new RabbitMQEventBus(builder.Configuration["RabbitMQ:HostName"] ?? "localhost", logger);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Subscribe to events
var eventBus = app.Services.GetRequiredService<IEventBus>();
var serviceProvider = app.Services;

eventBus.Subscribe<LicenseApprovedEvent>(async @event =>
{
    using var scope = serviceProvider.CreateScope();
    var handler = scope.ServiceProvider.GetRequiredService<LicenseEventHandler>();
    await handler.HandleLicenseApprovedAsync(@event);
});

eventBus.Subscribe<LicenseRejectedEvent>(async @event =>
{
    using var scope = serviceProvider.CreateScope();
    var handler = scope.ServiceProvider.GetRequiredService<LicenseEventHandler>();
    await handler.HandleLicenseRejectedAsync(@event);
});

eventBus.Subscribe<LicenseExpiringEvent>(async @event =>
{
    using var scope = serviceProvider.CreateScope();
    var handler = scope.ServiceProvider.GetRequiredService<LicenseEventHandler>();
    await handler.HandleLicenseExpiringAsync(@event);
});

eventBus.Subscribe<PaymentCompletedEvent>(async @event =>
{
    using var scope = serviceProvider.CreateScope();
    var handler = scope.ServiceProvider.GetRequiredService<LicenseEventHandler>();
    await handler.HandlePaymentCompletedAsync(@event);
});

app.Run();
