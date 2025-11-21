using LicenseService.Application.Commands;
using LicenseService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LicenseService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LicensesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<LicensesController> _logger;

    public LicensesController(IMediator mediator, ILogger<LicensesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("apply")]
    public async Task<IActionResult> ApplyForLicense([FromBody] ApplyForLicenseCommand command)
    {
        try
        {
            var tenantId = GetTenantIdFromToken();
            command.TenantId = tenantId;

            var result = await _mediator.Send(command);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying for license");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLicense(Guid id)
    {
        try
        {
            var result = await _mediator.Send(new GetLicenseByIdQuery { LicenseId = id });

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting license {LicenseId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("tenant/{tenantId}")]
    [Authorize(Roles = "TenantAdmin,Staff")]
    public async Task<IActionResult> GetLicensesByTenant(Guid tenantId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _mediator.Send(new GetLicensesByTenantQuery
            {
                TenantId = tenantId,
                PageNumber = pageNumber,
                PageSize = pageSize
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting licenses for tenant {TenantId}", tenantId);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("my-licenses")]
    public async Task<IActionResult> GetMyLicenses()
    {
        try
        {
            var applicantId = GetUserIdFromToken();
            var result = await _mediator.Send(new GetLicensesByApplicantQuery { ApplicantId = applicantId });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting licenses for applicant");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "TenantAdmin,Staff")]
    public async Task<IActionResult> ApproveLicense(Guid id, [FromBody] ApproveLicenseCommand command)
    {
        try
        {
            command.LicenseId = id;
            command.ApprovedBy = GetUserIdFromToken();

            var result = await _mediator.Send(command);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving license {LicenseId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "TenantAdmin,Staff")]
    public async Task<IActionResult> RejectLicense(Guid id, [FromBody] RejectLicenseCommand command)
    {
        try
        {
            command.LicenseId = id;
            command.RejectedBy = GetUserIdFromToken();

            var result = await _mediator.Send(command);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting license {LicenseId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("expiring")]
    [Authorize(Roles = "TenantAdmin,Staff")]
    public async Task<IActionResult> GetExpiringLicenses([FromQuery] int days = 30)
    {
        try
        {
            var tenantId = GetTenantIdFromToken();
            var result = await _mediator.Send(new GetExpiringLicensesQuery
            {
                TenantId = tenantId,
                DaysUntilExpiry = days
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting expiring licenses");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPost("{id}/renew")]
    public async Task<IActionResult> RenewLicense(Guid id)
    {
        try
        {
            var userId = GetUserIdFromToken();
            var result = await _mediator.Send(new RenewLicenseCommand
            {
                LicenseId = id,
                RenewedBy = userId
            });

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error renewing license {LicenseId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("pending")]
    [Authorize(Roles = "TenantAdmin,Staff")]
    public async Task<IActionResult> GetPendingLicenses()
    {
        try
        {
            var tenantId = GetTenantIdFromToken();
            var result = await _mediator.Send(new GetPendingLicensesQuery { TenantId = tenantId });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending licenses");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    private Guid GetTenantIdFromToken()
    {
        var tenantIdClaim = User.Claims.FirstOrDefault(c => c.Type == "tenantId");
        return tenantIdClaim != null ? Guid.Parse(tenantIdClaim.Value) : Guid.Empty;
    }

    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : Guid.Empty;
    }
}
