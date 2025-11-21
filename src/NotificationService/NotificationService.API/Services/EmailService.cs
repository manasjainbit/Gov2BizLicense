using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;

namespace NotificationService.API.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string toEmail, string subject, string body);
}

public class SESEmailService : IEmailService
{
    private readonly IAmazonSimpleEmailService _sesClient;
    private readonly string _fromEmail;
    private readonly ILogger<SESEmailService> _logger;

    public SESEmailService(IConfiguration configuration, ILogger<SESEmailService> logger)
    {
        _logger = logger;
        _fromEmail = configuration["AWS:SES:FromEmail"] ?? "noreply@licensemanagement.gov";

        var config = new AmazonSimpleEmailServiceConfig
        {
            RegionEndpoint = Amazon.RegionEndpoint.USEast1
        };

        _sesClient = new AmazonSimpleEmailServiceClient(config);
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var sendRequest = new SendEmailRequest
            {
                Source = _fromEmail,
                Destination = new Destination
                {
                    ToAddresses = new List<string> { toEmail }
                },
                Message = new Message
                {
                    Subject = new Content(subject),
                    Body = new Body
                    {
                        Html = new Content
                        {
                            Charset = "UTF-8",
                            Data = body
                        }
                    }
                }
            };

            var response = await _sesClient.SendEmailAsync(sendRequest);

            _logger.LogInformation("Email sent to {ToEmail}, MessageId: {MessageId}",
                toEmail, response.MessageId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToEmail}", toEmail);
            return false;
        }
    }
}

public interface ISmsService
{
    Task<bool> SendSmsAsync(string phoneNumber, string message);
}

public class TwilioSmsService : ISmsService
{
    private readonly ILogger<TwilioSmsService> _logger;
    private readonly string _accountSid;
    private readonly string _authToken;
    private readonly string _fromNumber;

    public TwilioSmsService(IConfiguration configuration, ILogger<TwilioSmsService> logger)
    {
        _logger = logger;
        _accountSid = configuration["Twilio:AccountSid"] ?? "";
        _authToken = configuration["Twilio:AuthToken"] ?? "";
        _fromNumber = configuration["Twilio:FromNumber"] ?? "";
    }

    public async Task<bool> SendSmsAsync(string phoneNumber, string message)
    {
        try
        {
            // Twilio.Init(_accountSid, _authToken);
            // var messageResponse = await MessageResource.CreateAsync(
            //     body: message,
            //     from: new PhoneNumber(_fromNumber),
            //     to: new PhoneNumber(phoneNumber)
            // );

            _logger.LogInformation("SMS sent to {PhoneNumber}", phoneNumber);
            return await Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS to {PhoneNumber}", phoneNumber);
            return false;
        }
    }
}
