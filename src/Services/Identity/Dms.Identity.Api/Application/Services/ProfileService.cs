using Dms.Core.Constants;
using Dms.Identity.Domain.Models;
using IdentityServer4.Extensions;
using IdentityServer4.Models;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Dms.Identity.Api.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IUserClaimsPrincipalFactory<User> _userClaimsPrincipalFactory;
        private readonly ILogger _logger;

        public ProfileService(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            IUserClaimsPrincipalFactory<User> userClaimsPrincipalFactory,
            ILogger<ProfileService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
            _logger = logger;
        }

        public async Task GetProfileDataAsync(ProfileDataRequestContext context)
        {
            var sub = context.Subject.GetSubjectId();
            var user = await _userManager.FindByIdAsync(sub);
            var userClaims = await _userClaimsPrincipalFactory.CreateAsync(user);

            var claims = userClaims.Claims
                .Where(claim =>
                    context.RequestedClaimTypes.Contains(claim.Type)
                    || claim.Type == DmsClaimTypes.TenantId)
                .ToList();

            if (!string.IsNullOrWhiteSpace(user.Avatar))
            {
                claims.Add(new Claim(DmsClaimTypes.Avatar, user.Avatar));
            }

            if (user.EmployeeId.HasValue && !claims.Any(claim => claim.Type == DmsClaimTypes.PersonId))
            {
                claims.Add(new Claim(DmsClaimTypes.EmployeeId, user.EmployeeId.ToString()));
            }

            if (_userManager.SupportsUserRole)
            {
                var roles = await _userManager.GetRolesAsync(user);
                foreach (var roleName in roles)
                {
                    claims.Add(new Claim("role", roleName));
                    if (_roleManager.SupportsRoleClaims)
                    {
                        var role = await _roleManager.FindByNameAsync(roleName);
                        if (role != null)
                        {
                            claims.AddRange(await _roleManager.GetClaimsAsync(role));
                        }
                    }
                }
            }

            context.IssuedClaims = claims;
        }

        public async Task IsActiveAsync(IsActiveContext context)
        {
            var sub = context.Subject.GetSubjectId();
            var user = await _userManager.FindByIdAsync(sub);
            context.IsActive = user != null;
        }
    }
}
