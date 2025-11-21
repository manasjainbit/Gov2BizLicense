namespace Common.Models;

public class TenantContext
{
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public interface ITenantContext
{
    Guid TenantId { get; }
    string TenantName { get; }
    void SetTenant(Guid tenantId, string tenantName);
}

public class CurrentTenantContext : ITenantContext
{
    private Guid _tenantId;
    private string _tenantName = string.Empty;

    public Guid TenantId => _tenantId;
    public string TenantName => _tenantName;

    public void SetTenant(Guid tenantId, string tenantName)
    {
        _tenantId = tenantId;
        _tenantName = tenantName;
    }
}
