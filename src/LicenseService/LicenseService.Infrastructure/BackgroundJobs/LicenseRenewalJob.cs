using EventBus;
using EventBus.Events;
using LicenseService.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace LicenseService.Infrastructure.BackgroundJobs;

public class LicenseRenewalJob
{
    private readonly ILicenseRepository _licenseRepository;
    private readonly IEventBus _eventBus;
    private readonly ILogger<LicenseRenewalJob> _logger;

    public LicenseRenewalJob(
        ILicenseRepository licenseRepository,
        IEventBus eventBus,
        ILogger<LicenseRenewalJob> logger)
    {
        _licenseRepository = licenseRepository;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task CheckExpiringLicensesAsync()
    {
        _logger.LogInformation("Starting expiring licenses check job");

        try
        {
            // Check for licenses expiring in 30, 15, 7, and 1 day(s)
            var reminderDays = new[] { 30, 15, 7, 1 };

            foreach (var days in reminderDays)
            {
                var expiryDate = DateTime.UtcNow.AddDays(days);
                var expiringLicenses = await _licenseRepository.GetExpiringLicensesAsync(Guid.Empty, expiryDate);

                foreach (var license in expiringLicenses)
                {
                    _eventBus.Publish(new LicenseExpiringEvent
                    {
                        TenantId = license.TenantId,
                        LicenseId = license.Id,
                        ApplicantId = license.ApplicantId,
                        LicenseNumber = license.LicenseNumber,
                        ExpiryDate = license.ExpiryDate!.Value,
                        DaysUntilExpiry = days
                    });

                    _logger.LogInformation(
                        "Renewal reminder sent for license {LicenseNumber}, expires in {Days} days",
                        license.LicenseNumber, days);
                }
            }

            _logger.LogInformation("Completed expiring licenses check job");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in expiring licenses check job");
            throw;
        }
    }

    public async Task MarkExpiredLicensesAsync()
    {
        _logger.LogInformation("Starting mark expired licenses job");

        try
        {
            var expiredLicenses = await _licenseRepository.GetExpiringLicensesAsync(
                Guid.Empty,
                DateTime.UtcNow.AddDays(-1));

            foreach (var license in expiredLicenses)
            {
                if (license.ExpiryDate < DateTime.UtcNow && license.IsActive)
                {
                    license.MarkAsExpired();
                    await _licenseRepository.UpdateAsync(license);

                    _logger.LogInformation("License {LicenseNumber} marked as expired", license.LicenseNumber);
                }
            }

            await _licenseRepository.SaveChangesAsync();

            _logger.LogInformation("Completed mark expired licenses job");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in mark expired licenses job");
            throw;
        }
    }
}
