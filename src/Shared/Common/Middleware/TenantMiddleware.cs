using System.IdentityModel.Tokens.Jwt;
using Common.Models;
using Microsoft.AspNetCore.Http;

namespace Common.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        // Extract tenant from JWT token
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (!string.IsNullOrEmpty(token))
        {
            var handler = new JwtSecurityTokenHandler();
            if (handler.CanReadToken(token))
            {
                var jwtToken = handler.ReadJwtToken(token);
                var tenantIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "tenantId");
                var tenantNameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "tenantName");

                if (tenantIdClaim != null && Guid.TryParse(tenantIdClaim.Value, out var tenantId))
                {
                    tenantContext.SetTenant(tenantId, tenantNameClaim?.Value ?? string.Empty);
                }
            }
        }

        // Alternative: Extract from subdomain
        // var host = context.Request.Host.Host;
        // var subdomain = ExtractSubdomain(host);
        // Look up tenant by subdomain

        await _next(context);
    }

    private string ExtractSubdomain(string host)
    {
        var parts = host.Split('.');
        return parts.Length > 2 ? parts[0] : string.Empty;
    }
}
