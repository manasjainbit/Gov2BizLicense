namespace LicenseService.Domain.Entities;

public class License
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ApplicantId { get; set; }
    public Guid LicenseTypeId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public LicenseStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int RenewalCount { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? ModifiedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    // Navigation properties
    public LicenseType? LicenseType { get; set; }
    public ICollection<LicenseHistory> History { get; set; } = new List<LicenseHistory>();

    public void Approve(Guid approvedBy, DateTime issueDate, DateTime expiryDate)
    {
        if (Status != LicenseStatus.Pending)
            throw new InvalidOperationException("Only pending licenses can be approved");

        Status = LicenseStatus.Approved;
        ApprovalDate = DateTime.UtcNow;
        IssueDate = issueDate;
        ExpiryDate = expiryDate;
        IsActive = true;
        ModifiedBy = approvedBy;
        ModifiedDate = DateTime.UtcNow;

        AddHistory("License approved", approvedBy);
    }

    public void Reject(Guid rejectedBy, string reason)
    {
        if (Status != LicenseStatus.Pending)
            throw new InvalidOperationException("Only pending licenses can be rejected");

        Status = LicenseStatus.Rejected;
        IsActive = false;
        Notes = reason;
        ModifiedBy = rejectedBy;
        ModifiedDate = DateTime.UtcNow;

        AddHistory($"License rejected: {reason}", rejectedBy);
    }

    public void Renew(int validityMonths)
    {
        if (Status != LicenseStatus.Active && Status != LicenseStatus.Expired)
            throw new InvalidOperationException("Only active or expired licenses can be renewed");

        ExpiryDate = DateTime.UtcNow.AddMonths(validityMonths);
        Status = LicenseStatus.Active;
        IsActive = true;
        RenewalCount++;
        ModifiedDate = DateTime.UtcNow;

        AddHistory($"License renewed (count: {RenewalCount})", ModifiedBy);
    }

    public void MarkAsExpired()
    {
        Status = LicenseStatus.Expired;
        IsActive = false;
        ModifiedDate = DateTime.UtcNow;

        AddHistory("License expired", null);
    }

    private void AddHistory(string action, Guid? performedBy)
    {
        History.Add(new LicenseHistory
        {
            Id = Guid.NewGuid(),
            LicenseId = Id,
            Action = action,
            PerformedBy = performedBy,
            PerformedDate = DateTime.UtcNow,
            Status = Status.ToString()
        });
    }
}

public enum LicenseStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Active = 3,
    Expired = 4,
    Suspended = 5
}

public class LicenseType
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Fee { get; set; }
    public int ValidityPeriodMonths { get; set; }
    public string? RequiredDocuments { get; set; } // JSON array
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }

    public ICollection<License> Licenses { get; set; } = new List<License>();
}

public class LicenseHistory
{
    public Guid Id { get; set; }
    public Guid LicenseId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid? PerformedBy { get; set; }
    public DateTime PerformedDate { get; set; }

    public License? License { get; set; }
}
