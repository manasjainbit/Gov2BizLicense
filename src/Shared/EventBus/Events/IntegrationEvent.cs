namespace EventBus.Events;

public abstract class IntegrationEvent
{
    public Guid Id { get; }
    public DateTime CreatedAt { get; }
    public Guid TenantId { get; set; }

    protected IntegrationEvent()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }
}

// License Events
public class LicenseApplicationSubmittedEvent : IntegrationEvent
{
    public Guid LicenseId { get; set; }
    public Guid ApplicantId { get; set; }
    public string LicenseType { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}

public class LicenseApprovedEvent : IntegrationEvent
{
    public Guid LicenseId { get; set; }
    public Guid ApplicantId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}

public class LicenseRejectedEvent : IntegrationEvent
{
    public Guid LicenseId { get; set; }
    public Guid ApplicantId { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class LicenseExpiringEvent : IntegrationEvent
{
    public Guid LicenseId { get; set; }
    public Guid ApplicantId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
    public int DaysUntilExpiry { get; set; }
}

// Payment Events
public class PaymentCreatedEvent : IntegrationEvent
{
    public Guid PaymentId { get; set; }
    public Guid LicenseId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
}

public class PaymentCompletedEvent : IntegrationEvent
{
    public Guid PaymentId { get; set; }
    public Guid LicenseId { get; set; }
    public decimal Amount { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
}

public class PaymentFailedEvent : IntegrationEvent
{
    public Guid PaymentId { get; set; }
    public Guid LicenseId { get; set; }
    public string Reason { get; set; } = string.Empty;
}

// Document Events
public class DocumentUploadedEvent : IntegrationEvent
{
    public Guid DocumentId { get; set; }
    public Guid LicenseId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
}

public class DocumentVerifiedEvent : IntegrationEvent
{
    public Guid DocumentId { get; set; }
    public Guid LicenseId { get; set; }
    public Guid VerifiedBy { get; set; }
    public bool IsValid { get; set; }
}
