using EventBus;
using EventBus.Events;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Services;
using PaymentService.Domain.Entities;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly IEventBus _eventBus;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentProcessor paymentProcessor,
        IEventBus eventBus,
        ILogger<PaymentsController> logger)
    {
        _paymentProcessor = paymentProcessor;
        _eventBus = eventBus;
        _logger = logger;
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentDto dto)
    {
        try
        {
            var paymentRequest = new PaymentRequest
            {
                CardNumber = dto.CardNumber,
                ExpiryMonth = dto.ExpiryMonth,
                ExpiryYear = dto.ExpiryYear,
                Cvv = dto.Cvv,
                CardHolderName = dto.CardHolderName
            };

            var result = await _paymentProcessor.ProcessPaymentAsync(dto.LicenseId, paymentRequest);

            if (result.Success)
            {
                _eventBus.Publish(new PaymentCompletedEvent
                {
                    TenantId = GetTenantIdFromToken(),
                    PaymentId = dto.LicenseId,
                    LicenseId = dto.LicenseId,
                    Amount = dto.Amount,
                    TransactionId = result.TransactionId,
                    PaymentDate = DateTime.UtcNow
                });

                return Ok(new
                {
                    success = true,
                    transactionId = result.TransactionId,
                    message = result.Message
                });
            }

            _eventBus.Publish(new PaymentFailedEvent
            {
                TenantId = GetTenantIdFromToken(),
                PaymentId = dto.LicenseId,
                LicenseId = dto.LicenseId,
                Reason = result.Message
            });

            return BadRequest(new { success = false, message = result.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment");
            return StatusCode(500, "An error occurred while processing payment");
        }
    }

    [HttpPost("{id}/refund")]
    [Authorize(Roles = "TenantAdmin")]
    public async Task<IActionResult> RefundPayment(Guid id, [FromBody] RefundDto dto)
    {
        try
        {
            var result = await _paymentProcessor.RefundPaymentAsync(id, dto.Amount, dto.Reason);

            if (result.Success)
                return Ok(new { success = true, message = result.Message });

            return BadRequest(new { success = false, message = result.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refunding payment");
            return StatusCode(500, "An error occurred while processing refund");
        }
    }

    private Guid GetTenantIdFromToken()
    {
        var tenantIdClaim = User.Claims.FirstOrDefault(c => c.Type == "tenantId");
        return tenantIdClaim != null ? Guid.Parse(tenantIdClaim.Value) : Guid.Empty;
    }
}

public class ProcessPaymentDto
{
    public Guid LicenseId { get; set; }
    public decimal Amount { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string ExpiryMonth { get; set; } = string.Empty;
    public string ExpiryYear { get; set; } = string.Empty;
    public string Cvv { get; set; } = string.Empty;
    public string CardHolderName { get; set; } = string.Empty;
}

public class RefundDto
{
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
}
