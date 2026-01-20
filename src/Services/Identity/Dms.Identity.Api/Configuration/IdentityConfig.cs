using IdentityServer4;
using IdentityServer4.Models;

namespace Dms.Identity.Api.Configuration
{
    public class IdentityConfig
    {
        public static IEnumerable<IdentityResource> GetIdentityResources()
        {
            return new List<IdentityResource>
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Email(),
                new IdentityResources.Profile(),
            };
        }

        public static IEnumerable<ApiResource> GetApiResources()
        {
            return new List<ApiResource>
            {
                new ApiResource("clinic-api", "Clinic Api")
                {
                    Scopes = { "clinic.read", "clinic.write" }
                },
                new ApiResource("common-api", "Common Api")
                {
                    Scopes = { "common.read", "common.write" }
                },
                new ApiResource("appointment-api", "Appointment Api")
                {
                    Scopes = { "appointment.read", "appointment.read" }
                },
                new ApiResource("payment-api", "Payment Api")
                {
                    Scopes = { "payment.read", "payment.read" }
                },
                new ApiResource("warehouse-api", "Warehouse Api")
                {
                    Scopes = { "warehouse.read", "warehouse.read" }
                }
            };
        }

        public static IEnumerable<Client> GetClients(Dictionary<string, string> clientUrls)
        {
            return new[]
            {
                new Client
                {
                    ClientId = "dms.front",
                    ClientName = "DMS Front OpenId Client",
                    RequireClientSecret = false,
                    AllowedGrantTypes = GrantTypes.CodeAndClientCredentials,
                    AllowOfflineAccess = true,
                    AllowAccessTokensViaBrowser = true,
                    AlwaysIncludeUserClaimsInIdToken = true,
                    UpdateAccessTokenClaimsOnRefresh = true,
                    RequireConsent = false,
                    RedirectUris =           { $"{clientUrls["SpaClient"]}/", $"{clientUrls["SpaClient"]}/auth/callback" },
                    PostLogoutRedirectUris = { $"{clientUrls["SpaClient"]}/" },
                    AllowedCorsOrigins =     { $"{clientUrls["SpaClient"]}" },
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.OfflineAccess,
                        "clinic.read",
                        "clinic.write",
                        "common.read",
                        "common.write",
                        "appointment.read",
                        "appointment.write",
                        "payment.read",
                        "payment.write",
                        "warehouse.read",
                        "warehouse.read"
                    },
                    AccessTokenLifetime = 7200, // 2 hours
                    IdentityTokenLifetime= 7200, // 2 hours
                    AbsoluteRefreshTokenLifetime = 86400 // 24 hours
                },
            };
        }
    }
}
