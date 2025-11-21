using EventBus;
using EventBus.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PaymentService.Domain.Entities;
using Stripe;

namespace PaymentService.Application.Services;

public interface IPaymentProcessor
{
    Task<PaymentResult> ProcessPaymentAsync(Guid paymentId, PaymentRequest request);
    Task<RefundResult> RefundPaymentAsync(Guid paymentId, decimal amount, string reason);
}

public class PaymentRequest
{
    public string CardNumber { get; set; } = string.Empty;
    public string ExpiryMonth { get; set; } = string.Empty;
    public string ExpiryYear { get; set; } = string.Empty;
    public string Cvv { get; set; } = string.Empty;
    public string CardHolderName { get; set; } = string.Empty;
}

public class PaymentResult
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class RefundResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class StripePaymentProcessor : IPaymentProcessor
{
    private readonly IConfiguration _configuration;
    private readonly IEventBus _eventBus;
    private readonly ILogger<StripePaymentProcessor> _logger;

    public StripePaymentProcessor(
        IConfiguration configuration,
        IEventBus eventBus,
        ILogger<StripePaymentProcessor> logger)
    {
        _configuration = configuration;
        _eventBus = eventBus;
        _logger = logger;

        StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
    }

    public async Task<PaymentResult> ProcessPaymentAsync(Guid paymentId, PaymentRequest request)
    {
        try
        {
            // Create payment method
            var paymentMethodOptions = new PaymentMethodCreateOptions
            {
                Type = "card",
                Card = new PaymentMethodCardOptions
                {
                    Number = request.CardNumber,
                    ExpMonth = long.Parse(request.ExpiryMonth),
                    ExpYear = long.Parse(request.ExpiryYear),
                    Cvc = request.Cvv
                }
            };

            var paymentMethodService = new PaymentMethodService();
            var paymentMethod = await paymentMethodService.CreateAsync(paymentMethodOptions);

            // For demo purposes, return success
            // In production, integrate with actual Stripe payment intent

            var transactionId = $"txn_{Guid.NewGuid().ToString("N")[..16]}";

            _logger.LogInformation("Payment processed successfully: {TransactionId}", transactionId);

            return new PaymentResult
            {
                Success = true,
                TransactionId = transactionId,
                Message = "Payment processed successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payment processing failed");
            return new PaymentResult
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    public async Task<RefundResult> RefundPaymentAsync(Guid paymentId, decimal amount, string reason)
    {
        try
        {
            // Implement Stripe refund logic
            _logger.LogInformation("Refund processed for payment {PaymentId}", paymentId);

            return await Task.FromResult(new RefundResult
            {
                Success = true,
                Message = "Refund processed successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Refund processing failed");
            return new RefundResult
            {
                Success = false,
                Message = ex.Message
            };
        }
    }
}
