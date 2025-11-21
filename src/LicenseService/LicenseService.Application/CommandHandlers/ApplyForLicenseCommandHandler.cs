using EventBus;
using EventBus.Events;
using LicenseService.Application.Commands;
using LicenseService.Application.Interfaces;
using LicenseService.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LicenseService.Application.CommandHandlers;

public class ApplyForLicenseCommandHandler : IRequestHandler<ApplyForLicenseCommand, ApplyForLicenseResult>
{
    private readonly ILicenseRepository _licenseRepository;
    private readonly IEventBus _eventBus;
    private readonly ILogger<ApplyForLicenseCommandHandler> _logger;

    public ApplyForLicenseCommandHandler(
        ILicenseRepository licenseRepository,
        IEventBus eventBus,
        ILogger<ApplyForLicenseCommandHandler> logger)
    {
        _licenseRepository = licenseRepository;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApplyForLicenseResult> Handle(ApplyForLicenseCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get license type to determine fee and validity
            var licenseType = await _licenseRepository.GetLicenseTypeByIdAsync(request.LicenseTypeId);
            if (licenseType == null)
                return new ApplyForLicenseResult { Success = false, Message = "Invalid license type" };

            // Create license application
            var license = new License
            {
                Id = Guid.NewGuid(),
                TenantId = request.TenantId,
                ApplicantId = request.ApplicantId,
                LicenseTypeId = request.LicenseTypeId,
                LicenseNumber = GenerateLicenseNumber(licenseType.Name),
                Status = LicenseStatus.Pending,
                ApplicationDate = DateTime.UtcNow,
                IsActive = false,
                RenewalCount = 0,
                CreatedDate = DateTime.UtcNow
            };

            await _licenseRepository.AddAsync(license);
            await _licenseRepository.SaveChangesAsync();

            _logger.LogInformation("License application submitted: {LicenseId} for tenant {TenantId}",
                license.Id, request.TenantId);

            // Publish event for payment processing
            _eventBus.Publish(new LicenseApplicationSubmittedEvent
            {
                TenantId = request.TenantId,
                LicenseId = license.Id,
                ApplicantId = request.ApplicantId,
                LicenseType = licenseType.Name,
                Fee = licenseType.Fee
            });

            return new ApplyForLicenseResult
            {
                Success = true,
                LicenseId = license.Id,
                Message = "License application submitted successfully",
                Fee = licenseType.Fee
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error applying for license");
            return new ApplyForLicenseResult { Success = false, Message = "An error occurred while processing your application" };
        }
    }

    private string GenerateLicenseNumber(string licenseTypeName)
    {
        var prefix = new string(licenseTypeName.Where(char.IsLetter).Take(3).ToArray()).ToUpper();
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(1000, 9999);
        return $"{prefix}-{timestamp}-{random}";
    }
}

public class ApproveLicenseCommandHandler : IRequestHandler<ApproveLicenseCommand, ApproveLicenseResult>
{
    private readonly ILicenseRepository _licenseRepository;
    private readonly IEventBus _eventBus;
    private readonly ILogger<ApproveLicenseCommandHandler> _logger;

    public ApproveLicenseCommandHandler(
        ILicenseRepository licenseRepository,
        IEventBus eventBus,
        ILogger<ApproveLicenseCommandHandler> logger)
    {
        _licenseRepository = licenseRepository;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApproveLicenseResult> Handle(ApproveLicenseCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var license = await _licenseRepository.GetByIdAsync(request.LicenseId);
            if (license == null)
                return new ApproveLicenseResult { Success = false, Message = "License not found" };

            var licenseType = await _licenseRepository.GetLicenseTypeByIdAsync(license.LicenseTypeId);
            if (licenseType == null)
                return new ApproveLicenseResult { Success = false, Message = "License type not found" };

            var issueDate = DateTime.UtcNow;
            var expiryDate = issueDate.AddMonths(licenseType.ValidityPeriodMonths);

            license.Approve(request.ApprovedBy, issueDate, expiryDate);

            await _licenseRepository.UpdateAsync(license);
            await _licenseRepository.SaveChangesAsync();

            _logger.LogInformation("License approved: {LicenseId}", license.Id);

            // Publish event
            _eventBus.Publish(new LicenseApprovedEvent
            {
                TenantId = license.TenantId,
                LicenseId = license.Id,
                ApplicantId = license.ApplicantId,
                LicenseNumber = license.LicenseNumber,
                IssueDate = issueDate,
                ExpiryDate = expiryDate
            });

            return new ApproveLicenseResult
            {
                Success = true,
                Message = "License approved successfully",
                IssueDate = issueDate,
                ExpiryDate = expiryDate,
                LicenseNumber = license.LicenseNumber
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving license");
            return new ApproveLicenseResult { Success = false, Message = "An error occurred while approving the license" };
        }
    }
}

public class RejectLicenseCommandHandler : IRequestHandler<RejectLicenseCommand, RejectLicenseResult>
{
    private readonly ILicenseRepository _licenseRepository;
    private readonly IEventBus _eventBus;
    private readonly ILogger<RejectLicenseCommandHandler> _logger;

    public RejectLicenseCommandHandler(
        ILicenseRepository licenseRepository,
        IEventBus eventBus,
        ILogger<RejectLicenseCommandHandler> logger)
    {
        _licenseRepository = licenseRepository;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<RejectLicenseResult> Handle(RejectLicenseCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var license = await _licenseRepository.GetByIdAsync(request.LicenseId);
            if (license == null)
                return new RejectLicenseResult { Success = false, Message = "License not found" };

            license.Reject(request.RejectedBy, request.Reason);

            await _licenseRepository.UpdateAsync(license);
            await _licenseRepository.SaveChangesAsync();

            _logger.LogInformation("License rejected: {LicenseId}", license.Id);

            // Publish event
            _eventBus.Publish(new LicenseRejectedEvent
            {
                TenantId = license.TenantId,
                LicenseId = license.Id,
                ApplicantId = license.ApplicantId,
                Reason = request.Reason
            });

            return new RejectLicenseResult
            {
                Success = true,
                Message = "License rejected successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting license");
            return new RejectLicenseResult { Success = false, Message = "An error occurred while rejecting the license" };
        }
    }
}
