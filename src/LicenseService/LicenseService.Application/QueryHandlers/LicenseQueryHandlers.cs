using LicenseService.Application.DTOs;
using LicenseService.Application.Interfaces;
using LicenseService.Application.Queries;
using MediatR;

namespace LicenseService.Application.QueryHandlers;

public class GetLicenseByIdQueryHandler : IRequestHandler<GetLicenseByIdQuery, LicenseDto?>
{
    private readonly ILicenseRepository _repository;

    public GetLicenseByIdQueryHandler(ILicenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<LicenseDto?> Handle(GetLicenseByIdQuery request, CancellationToken cancellationToken)
    {
        var license = await _repository.GetByIdAsync(request.LicenseId);
        if (license == null) return null;

        var licenseType = await _repository.GetLicenseTypeByIdAsync(license.LicenseTypeId);

        return new LicenseDto
        {
            Id = license.Id,
            TenantId = license.TenantId,
            ApplicantId = license.ApplicantId,
            LicenseNumber = license.LicenseNumber,
            Status = license.Status.ToString(),
            LicenseTypeName = licenseType?.Name ?? string.Empty,
            ApplicationDate = license.ApplicationDate,
            ApprovalDate = license.ApprovalDate,
            IssueDate = license.IssueDate,
            ExpiryDate = license.ExpiryDate,
            RenewalCount = license.RenewalCount,
            IsActive = license.IsActive,
            Notes = license.Notes
        };
    }
}

public class GetLicensesByTenantQueryHandler : IRequestHandler<GetLicensesByTenantQuery, List<LicenseDto>>
{
    private readonly ILicenseRepository _repository;

    public GetLicensesByTenantQueryHandler(ILicenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LicenseDto>> Handle(GetLicensesByTenantQuery request, CancellationToken cancellationToken)
    {
        var licenses = await _repository.GetByTenantIdAsync(request.TenantId, request.PageNumber, request.PageSize);

        var result = new List<LicenseDto>();
        foreach (var license in licenses)
        {
            var licenseType = await _repository.GetLicenseTypeByIdAsync(license.LicenseTypeId);
            result.Add(new LicenseDto
            {
                Id = license.Id,
                TenantId = license.TenantId,
                ApplicantId = license.ApplicantId,
                LicenseNumber = license.LicenseNumber,
                Status = license.Status.ToString(),
                LicenseTypeName = licenseType?.Name ?? string.Empty,
                ApplicationDate = license.ApplicationDate,
                ApprovalDate = license.ApprovalDate,
                IssueDate = license.IssueDate,
                ExpiryDate = license.ExpiryDate,
                RenewalCount = license.RenewalCount,
                IsActive = license.IsActive,
                Notes = license.Notes
            });
        }

        return result;
    }
}

public class GetExpiringLicensesQueryHandler : IRequestHandler<GetExpiringLicensesQuery, List<LicenseDto>>
{
    private readonly ILicenseRepository _repository;

    public GetExpiringLicensesQueryHandler(ILicenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LicenseDto>> Handle(GetExpiringLicensesQuery request, CancellationToken cancellationToken)
    {
        var expiryDate = DateTime.UtcNow.AddDays(request.DaysUntilExpiry);
        var licenses = await _repository.GetExpiringLicensesAsync(request.TenantId, expiryDate);

        var result = new List<LicenseDto>();
        foreach (var license in licenses)
        {
            var licenseType = await _repository.GetLicenseTypeByIdAsync(license.LicenseTypeId);
            result.Add(new LicenseDto
            {
                Id = license.Id,
                TenantId = license.TenantId,
                ApplicantId = license.ApplicantId,
                LicenseNumber = license.LicenseNumber,
                Status = license.Status.ToString(),
                LicenseTypeName = licenseType?.Name ?? string.Empty,
                ApplicationDate = license.ApplicationDate,
                ApprovalDate = license.ApprovalDate,
                IssueDate = license.IssueDate,
                ExpiryDate = license.ExpiryDate,
                RenewalCount = license.RenewalCount,
                IsActive = license.IsActive,
                Notes = license.Notes
            });
        }

        return result;
    }
}
