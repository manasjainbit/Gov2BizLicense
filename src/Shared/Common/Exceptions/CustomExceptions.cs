namespace Common.Exceptions;

public class TenantNotFoundException : Exception
{
    public TenantNotFoundException(string tenantId)
        : base($"Tenant with ID '{tenantId}' was not found.")
    {
    }
}

public class UnauthorizedTenantAccessException : Exception
{
    public UnauthorizedTenantAccessException()
        : base("Unauthorized access to tenant data.")
    {
    }
}

public class BusinessRuleValidationException : Exception
{
    public BusinessRuleValidationException(string message)
        : base(message)
    {
    }
}

public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string entityName, string entityId)
        : base($"{entityName} with ID '{entityId}' was not found.")
    {
    }
}

public class PaymentFailedException : Exception
{
    public PaymentFailedException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

public class DocumentUploadException : Exception
{
    public DocumentUploadException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
