using LicenseService.Domain.Entities;

namespace LicenseService.Application.Interfaces;

public interface ILicenseRepository
{
    Task<License?> GetByIdAsync(Guid id);
    Task<List<License>> GetByTenantIdAsync(Guid tenantId, int pageNumber, int pageSize);
    Task<List<License>> GetByApplicantIdAsync(Guid applicantId);
    Task<List<License>> GetExpiringLicensesAsync(Guid tenantId, DateTime expiryDate);
    Task<List<License>> GetPendingLicensesAsync(Guid tenantId);
    Task<LicenseType?> GetLicenseTypeByIdAsync(Guid id);
    Task<List<LicenseType>> GetLicenseTypesByTenantIdAsync(Guid tenantId);
    Task AddAsync(License license);
    Task UpdateAsync(License license);
    Task DeleteAsync(Guid id);
    Task SaveChangesAsync();
}
