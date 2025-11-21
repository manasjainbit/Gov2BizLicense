using LicenseService.Application.Interfaces;
using LicenseService.Domain.Entities;
using LicenseService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LicenseService.Infrastructure.Repositories;

public class LicenseRepository : ILicenseRepository
{
    private readonly LicenseDbContext _context;

    public LicenseRepository(LicenseDbContext context)
    {
        _context = context;
    }

    public async Task<License?> GetByIdAsync(Guid id)
    {
        return await _context.Licenses
            .Include(l => l.LicenseType)
            .Include(l => l.History)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<List<License>> GetByTenantIdAsync(Guid tenantId, int pageNumber, int pageSize)
    {
        return await _context.Licenses
            .Include(l => l.LicenseType)
            .OrderByDescending(l => l.CreatedDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<License>> GetByApplicantIdAsync(Guid applicantId)
    {
        return await _context.Licenses
            .Include(l => l.LicenseType)
            .Where(l => l.ApplicantId == applicantId)
            .OrderByDescending(l => l.CreatedDate)
            .ToListAsync();
    }

    public async Task<List<License>> GetExpiringLicensesAsync(Guid tenantId, DateTime expiryDate)
    {
        return await _context.Licenses
            .Include(l => l.LicenseType)
            .Where(l => l.IsActive && l.ExpiryDate <= expiryDate && l.ExpiryDate > DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task<List<License>> GetPendingLicensesAsync(Guid tenantId)
    {
        return await _context.Licenses
            .Include(l => l.LicenseType)
            .Where(l => l.Status == LicenseStatus.Pending)
            .OrderBy(l => l.ApplicationDate)
            .ToListAsync();
    }

    public async Task<LicenseType?> GetLicenseTypeByIdAsync(Guid id)
    {
        return await _context.LicenseTypes.FindAsync(id);
    }

    public async Task<List<LicenseType>> GetLicenseTypesByTenantIdAsync(Guid tenantId)
    {
        return await _context.LicenseTypes
            .Where(lt => lt.IsActive)
            .ToListAsync();
    }

    public async Task AddAsync(License license)
    {
        await _context.Licenses.AddAsync(license);
    }

    public async Task UpdateAsync(License license)
    {
        _context.Licenses.Update(license);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var license = await _context.Licenses.FindAsync(id);
        if (license != null)
        {
            _context.Licenses.Remove(license);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
