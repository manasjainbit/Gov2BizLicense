using MediatR;

namespace LicenseService.Application.Commands;

public class ApplyForLicenseCommand : IRequest<ApplyForLicenseResult>
{
    public Guid TenantId { get; set; }
    public Guid ApplicantId { get; set; }
    public Guid LicenseTypeId { get; set; }
    public Dictionary<string, object> ApplicationData { get; set; } = new();
}

public class ApplyForLicenseResult
{
    public bool Success { get; set; }
    public Guid LicenseId { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}

public class ApproveLicenseCommand : IRequest<ApproveLicenseResult>
{
    public Guid LicenseId { get; set; }
    public Guid ApprovedBy { get; set; }
    public string? Notes { get; set; }
}

public class ApproveLicenseResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
}

public class RejectLicenseCommand : IRequest<RejectLicenseResult>
{
    public Guid LicenseId { get; set; }
    public Guid RejectedBy { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class RejectLicenseResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class RenewLicenseCommand : IRequest<RenewLicenseResult>
{
    public Guid LicenseId { get; set; }
    public Guid RenewedBy { get; set; }
}

public class RenewLicenseResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime NewExpiryDate { get; set; }
    public decimal RenewalFee { get; set; }
}
