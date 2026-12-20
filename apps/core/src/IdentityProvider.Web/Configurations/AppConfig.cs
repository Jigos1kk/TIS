using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace IdentityProvider.Web.Configurations
{
    public static class AppConfig
    {
        // Identity Resources - что можно запрашивать о пользователе
        public static IEnumerable<IdentityResource> IdentityResources =>
            new IdentityResource[]
            {
                new IdentityResources.OpenId(),      // Обязательный для OIDC
                new IdentityResources.Profile(),     // name, family_name, given_name и т.д.
                new IdentityResources.Email(),       // email, email_verified
                new IdentityResource
                {
                    Name = "roles",
                    DisplayName = "User roles",
                    UserClaims = { "role" }
                }
            };

        // API Scopes - к каким API можно получать доступ
        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
                new ApiScope("identity_provider_api", "Identity Provider API"),
                new ApiScope("api1", "My First API"),
            };

        // API Resources - защита API токенами
        public static IEnumerable<ApiResource> ApiResources =>
            new ApiResource[]
            {
                new ApiResource("identity_provider_api", "Identity Provider API")
                {
                    Scopes = { "identity_provider_api" }
                },
                new ApiResource("api1", "My First API")
                {
                    Scopes = { "api1" }
                }
            };

        // Clients - приложения, которые будут подключаться
        public static IEnumerable<Client> Clients =>
            new Client[]
            {
                // 1. MVC клиент (классическое веб-приложение)
                new Client
                {
                    ClientId = "mvc_client",
                    ClientName = "MVC Client",
                    ClientSecrets = { new Secret("mvc_secret".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,
                    RequirePkce = true,
                    
                    // Куда перенаправлять после логина
                    RedirectUris = { "https://localhost:5002/signin-oidc" },
                    // Куда перенаправлять после выхода
                    FrontChannelLogoutUri = "https://localhost:5002/signout-oidc",
                    PostLogoutRedirectUris = { "https://localhost:5002/signout-callback-oidc" },

                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        IdentityServerConstants.StandardScopes.Email,
                        "roles",
                        "api1"
                    },

                    AllowOfflineAccess = true,  // Для Refresh токенов
                    AccessTokenLifetime = 3600, // 1 час
                },
            };
    }
}