using Dms.Common.Constants;
using Dms.Core.Constants;
using Dms.Identity.Domain.Models;
using Dms.Identity.Infrastructure.Persistance.EntityFramework;
using Microsoft.AspNetCore.Identity;
using Npgsql;
using Polly;
using Polly.Retry;

namespace Dms.Identity.Api.Infrastructure
{
    public class DmsIdentityDbContextSeed
    {
        public async Task SeedAsync(DmsIdentityDbContext context, IServiceProvider services, int reply = 0)
        {
            var env = services.GetService<IWebHostEnvironment>();
            var logger = services.GetService<ILogger<DmsIdentityDbContextSeed>>();

            try
            {
                var roles = GetDefaultRoles();
                if (!context.Roles.Any())
                {
                    context.Roles.AddRange(roles);
                    await context.SaveChangesAsync();
                    foreach (var role in roles)
                    {
                        context.RoleClaims.AddRange(GetDefaultRoleClaims(role));
                    }
                    await context.SaveChangesAsync();
                }

                if (!context.Users.Any())
                {
                    var users = GetDefaultUsers();
                    context.Users.AddRange(users);
                    context.UserRoles.AddRange(GetDefaultUserRoles(users));
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                if (reply < 5)
                    reply++;
                logger.LogError(ex, "EXCEPTION ERROR while migrating {DbContextName}", nameof(DmsIdentityDbContextSeed));
                await SeedAsync(context, services, reply);
            }
        }

        private static User[] GetDefaultUsers()
        {
            var passwordHasher = new PasswordHasher<User>();

            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@dms.uz",
                UserName = "admin",
                PhoneNumber = "998999999999",
                NormalizedEmail = "ADMIN@DMS.UZ",
                NormalizedUserName = "ADMIN",
                SecurityStamp = Guid.NewGuid().ToString("D"),
                Avatar = "",
                EmailConfirmed = true
            };

            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Pa$$w0rd");

            return new[]
            {
                adminUser
            };
        }

        private static Role[] GetDefaultRoles()
        {
            var adminRole = new Role
            {
                Id = Roles.ADMIN.Id,
                Name = Roles.ADMIN.Name,
                DisplayName = "Администратор",
                NormalizedName = Roles.ADMIN.NormilizedName,
                ConcurrencyStamp = Guid.NewGuid().ToString("D")
            };

            var employeeRole = new Role
            {
                Id = Roles.EMPLOYEE.Id,
                Name = Roles.EMPLOYEE.Name,
                DisplayName = "Сотрудник",
                NormalizedName = Roles.EMPLOYEE.NormilizedName,
                ConcurrencyStamp = Guid.NewGuid().ToString("D")
            };

            var patientRole = new Role
            {
                Id = Roles.PATIENT.Id,
                Name = Roles.PATIENT.Name,
                DisplayName = "Пациент",
                NormalizedName = Roles.PATIENT.NormilizedName,
                ConcurrencyStamp = Guid.NewGuid().ToString("D")
            };

            var clinicAdmin = new Role
            {
                Id = Roles.CLINIC_ADMIN.Id,
                Name = Roles.CLINIC_ADMIN.Name,
                DisplayName = "Администратор ЛПУ",
                NormalizedName = Roles.CLINIC_ADMIN.NormilizedName,
                ConcurrencyStamp = Guid.NewGuid().ToString("D")
            };


            return new[]
            {
                adminRole,
                employeeRole,
                patientRole,
                clinicAdmin
            };
        }

        private static IdentityRoleClaim<Guid>[] GetDefaultRoleClaims(Role role)
        {
            if (role.Name == Roles.ADMIN.Name)
            {
                return new IdentityRoleClaim<Guid>[]
                {
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.ViewUsers, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.CreateUsers, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.EditUsers, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.DeleteUsers, RoleId = role.Id},

                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.ViewManuals, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.CreateManuals, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.EditManuals, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.DeleteManuals, RoleId = role.Id},

                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.ViewWarehouse, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.CreateIncome, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.CreateOutcome, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.EditIncome, RoleId = role.Id},
                    new IdentityRoleClaim<Guid>{ ClaimType = DmsClaimTypes.Permission, ClaimValue = Permissions.EditOutcome, RoleId = role.Id},
                };
            }

            return new IdentityRoleClaim<Guid>[0];
        }

        private static IdentityUserRole<Guid>[] GetDefaultUserRoles(User[] users)
        {
            var adminUserRole = new IdentityUserRole<Guid>
            {
                RoleId = Roles.ADMIN.Id,
                UserId = users[0].Id
            };

            return new[]
            {
                adminUserRole,
            };
        }

        private AsyncRetryPolicy CreatePolicy(ILogger<DmsIdentityDbContextSeed> logger, string prefix, int retries = 3)
        {
            return Policy.Handle<NpgsqlException>().WaitAndRetryAsync(retryCount: retries,
                sleepDurationProvider: retry => TimeSpan.FromSeconds(5),
                onRetry: (exception, timeSpan, retry, ctx) =>
                {
                    logger.LogWarning(exception,
                        "[{prefix}] Exception {ExceptionType} with message {Message} detected on attempt {retry} of {retries}",
                        prefix, exception.GetType().Name, exception.Message, retry, retries);
                });
        }
    }
}
