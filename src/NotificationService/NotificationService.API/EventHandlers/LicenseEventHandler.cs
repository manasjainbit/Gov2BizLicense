using EventBus;
using EventBus.Events;
using NotificationService.API.Services;

namespace NotificationService.API.EventHandlers;

public class LicenseEventHandler
{
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly ILogger<LicenseEventHandler> _logger;

    public LicenseEventHandler(
        IEmailService emailService,
        ISmsService smsService,
        ILogger<LicenseEventHandler> logger)
    {
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task HandleLicenseApprovedAsync(LicenseApprovedEvent @event)
    {
        _logger.LogInformation("Handling LicenseApprovedEvent for License {LicenseId}", @event.LicenseId);

        var subject = "License Application Approved";
        var body = $@"
            <h2>Congratulations!</h2>
            <p>Your license application has been approved.</p>
            <p><strong>License Number:</strong> {@event.LicenseNumber}</p>
            <p><strong>Issue Date:</strong> {@event.IssueDate:yyyy-MM-dd}</p>
            <p><strong>Expiry Date:</strong> {@event.ExpiryDate:yyyy-MM-dd}</p>
            <p>You can download your license certificate from the portal.</p>
        ";

        // In production, fetch user email from user service
        await _emailService.SendEmailAsync("applicant@example.com", subject, body);
    }

    public async Task HandleLicenseRejectedAsync(LicenseRejectedEvent @event)
    {
        _logger.LogInformation("Handling LicenseRejectedEvent for License {LicenseId}", @event.LicenseId);

        var subject = "License Application Rejected";
        var body = $@"
            <h2>Application Status Update</h2>
            <p>We regret to inform you that your license application has been rejected.</p>
            <p><strong>Reason:</strong> {@event.Reason}</p>
            <p>Please contact support for more information.</p>
        ";

        await _emailService.SendEmailAsync("applicant@example.com", subject, body);
    }

    public async Task HandleLicenseExpiringAsync(LicenseExpiringEvent @event)
    {
        _logger.LogInformation("Handling LicenseExpiringEvent for License {LicenseNumber}, expires in {Days} days",
            @event.LicenseNumber, @event.DaysUntilExpiry);

        var subject = $"License Expiring in {@event.DaysUntilExpiry} Days";
        var body = $@"
            <h2>License Renewal Reminder</h2>
            <p>Your license <strong>{@event.LicenseNumber}</strong> will expire in <strong>{@event.DaysUntilExpiry} days</strong>.</p>
            <p><strong>Expiry Date:</strong> {@event.ExpiryDate:yyyy-MM-dd}</p>
            <p>Please renew your license before it expires to avoid any disruption.</p>
            <p><a href=""https://portal.licensemanagement.gov/renew/{@event.LicenseId}"">Renew Now</a></p>
        ";

        await _emailService.SendEmailAsync("applicant@example.com", subject, body);

        // Send SMS for urgent renewals (7 days or less)
        if (@event.DaysUntilExpiry <= 7)
        {
            var smsMessage = $"Your license {@event.LicenseNumber} expires in {@event.DaysUntilExpiry} days. Renew now!";
            await _smsService.SendSmsAsync("+1234567890", smsMessage);
        }
    }

    public async Task HandlePaymentCompletedAsync(PaymentCompletedEvent @event)
    {
        _logger.LogInformation("Handling PaymentCompletedEvent for Payment {PaymentId}", @event.PaymentId);

        var subject = "Payment Received";
        var body = $@"
            <h2>Payment Confirmation</h2>
            <p>Your payment has been successfully processed.</p>
            <p><strong>Amount:</strong> {@event.Amount:C} {@event.Currency}</p>
            <p><strong>Transaction ID:</strong> {@event.TransactionId}</p>
            <p><strong>Date:</strong> {@event.PaymentDate:yyyy-MM-dd HH:mm}</p>
            <p>Thank you for your payment!</p>
        ";

        await _emailService.SendEmailAsync("applicant@example.com", subject, body);
    }
}
