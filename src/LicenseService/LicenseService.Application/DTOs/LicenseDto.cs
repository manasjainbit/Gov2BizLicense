namespace LicenseService.Application.DTOs;

public class LicenseDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ApplicantId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string LicenseTypeName { get; set; } = string.Empty;
    public DateTime ApplicationDate { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int RenewalCount { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }
}

public class LicenseTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Fee { get; set; }
    public int ValidityPeriodMonths { get; set; }
    public List<string> RequiredDocuments { get; set; } = new();
    public bool IsActive { get; set; }
}
