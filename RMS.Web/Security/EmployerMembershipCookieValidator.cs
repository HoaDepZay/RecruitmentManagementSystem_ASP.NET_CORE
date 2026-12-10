using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using RMS.Core.Interfaces;

namespace RMS.Web.Security;

public static class EmployerMembershipCookieValidator
{
    public static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        var identity = context.Principal?.Identity as ClaimsIdentity;
        if (identity == null || !identity.IsAuthenticated)
            return;

        var hasEmployerRole = identity.Claims.Any(claim => claim.Type == ClaimTypes.Role &&
            string.Equals(claim.Value, "EMPLOYER", StringComparison.OrdinalIgnoreCase));
        var hasCandidateRole = identity.Claims.Any(claim => claim.Type == ClaimTypes.Role &&
            string.Equals(claim.Value, "CANDIDATE", StringComparison.OrdinalIgnoreCase));
        if (!hasEmployerRole && !hasCandidateRole)
        {
            return;
        }

        if (!int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return;
        }

        var unitOfWork = context.HttpContext.RequestServices.GetService(typeof(IUnitOfWork)) as IUnitOfWork;
        var user = unitOfWork?.Users.GetById(userId);
        if (user == null || user.IsDeleted || !string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return;
        }

        var membership = unitOfWork.CompanyMembers.GetAll().FirstOrDefault(member => member.UserId == userId);
        var company = membership == null ? null : unitOfWork.Companies.GetById(membership.CompanyId);
        var employerAccess = membership != null && company != null && !company.IsDeleted &&
            string.Equals(company.Status, "APPROVED", StringComparison.OrdinalIgnoreCase);
        var baseRole = string.Equals(user.Role, "EMPLOYER", StringComparison.OrdinalIgnoreCase) && membership == null
            ? "CANDIDATE"
            : user.Role;
        var roles = new List<string> { baseRole };
        if (employerAccess)
            roles.Add("EMPLOYER");

        var previousRoles = identity.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray();
        var previousCompanyId = identity.FindFirst("CompanyId")?.Value;
        var previousCompanyRole = identity.FindFirst("CompanyRole")?.Value;

        foreach (var claim in identity.FindAll(ClaimTypes.Role).ToArray())
            identity.RemoveClaim(claim);
        foreach (var claim in identity.FindAll("CompanyId").ToArray())
            identity.RemoveClaim(claim);
        foreach (var claim in identity.FindAll("CompanyRole").ToArray())
            identity.RemoveClaim(claim);

        var currentRoles = roles
            .SelectMany(GetRoleClaims)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        foreach (var roleClaim in currentRoles)
            identity.AddClaim(new Claim(ClaimTypes.Role, roleClaim));

        if (employerAccess)
        {
            identity.AddClaim(new Claim("CompanyId", membership.CompanyId.ToString()));
            identity.AddClaim(new Claim("CompanyRole", membership.CompanyRole ?? "HR_STAFF"));
        }

        var claimsChanged = !previousRoles.OrderBy(value => value).SequenceEqual(currentRoles.OrderBy(value => value))
            || previousCompanyId != (employerAccess ? membership.CompanyId.ToString() : null)
            || previousCompanyRole != (employerAccess ? membership.CompanyRole : null);
        if (claimsChanged)
        {
            context.ShouldRenew = true;
            context.ReplacePrincipal(new ClaimsPrincipal(identity));
        }
    }

    private static string[] GetRoleClaims(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return Array.Empty<string>();

        var normalizedRole = role.Trim().ToUpperInvariant();
        return new[]
        {
            normalizedRole,
            normalizedRole.ToLowerInvariant(),
            char.ToUpperInvariant(normalizedRole[0]) + normalizedRole.Substring(1).ToLowerInvariant()
        };
    }
}
