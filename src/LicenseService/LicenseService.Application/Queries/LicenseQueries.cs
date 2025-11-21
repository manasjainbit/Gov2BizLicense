using LicenseService.Application.DTOs;
using MediatR;

namespace LicenseService.Application.Queries;

public class GetLicenseByIdQuery : IRequest<LicenseDto?>
{
    public Guid LicenseId { get; set; }
}

public class GetLicensesByTenantQuery : IRequest<List<LicenseDto>>
{
    public Guid TenantId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetLicensesByApplicantQuery : IRequest<List<LicenseDto>>
{
    public Guid ApplicantId { get; set; }
}

public class GetExpiringLicensesQuery : IRequest<List<LicenseDto>>
{
    public Guid TenantId { get; set; }
    public int DaysUntilExpiry { get; set; }
}

public class GetPendingLicensesQuery : IRequest<List<LicenseDto>>
{
    public Guid TenantId { get; set; }
}
