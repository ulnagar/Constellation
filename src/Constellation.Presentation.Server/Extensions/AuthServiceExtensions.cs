namespace Constellation.Presentation.Server.Extensions;

using Application.Domains.EnrolmentContext.Helpers;
using Application.Interfaces.Configuration;
using Constellation.Application.Models.Identity;
using Constellation.Core.Models.Auth;
using Constellation.Infrastructure.Identity.Authorization;
using Constellation.Infrastructure.Identity.ClaimsPrincipalFactories;
using Constellation.Infrastructure.Identity.Enrolments;
using Constellation.Infrastructure.Identity.MagicLink;
using Constellation.Infrastructure.Persistence.ConstellationContext;
using Constellation.Infrastructure.Persistence.EnrolmentContext;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Helpers.Identity;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

public static class AuthServiceExtensions
{
    public static IServiceCollection AddEnrolmentsAuth(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<EnrolmentsTokenProviderOptions>(o =>
        {
            o.Name = "EnrolmentsDataProtectorTokenProvider";
            o.TokenLifespan = TimeSpan.FromHours(24);
        });

        services.Configure<EnrolmentsAuthenticationConfiguration>(
            configuration.GetSection(EnrolmentsAuthenticationConfiguration.Section));
            
        services
            .AddIdentityCore<EnrolmentUser>()
            .AddClaimsPrincipalFactory<EnrolmentPortalUserClaimPrincipalFactory>()
            .AddEntityFrameworkStores<EnrolmentDbContext>()
            .AddTokenProvider<EnrolmentsDataProtectorTokenProvider<EnrolmentUser>>(EnrolmentsIdentityConstants.EmailTokenProvider)
            .AddTokenProvider<EnrolmentsPhoneNumberTokenProvider<EnrolmentUser>>(EnrolmentsIdentityConstants.PhoneTokenProvider)
            .AddUserManager<EnrolmentUserManager>()
            .AddSignInManager<EnrolmentSignInManager>();

        services
            .AddAuthentication()
            .AddCookie(EnrolmentsIdentityConstants.AuthenticationScheme, options =>
            {
                options.Cookie.Name = ".Enrolments.Portal";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.LoginPath = "/Enrolments/Account/Login";
                options.LogoutPath = "/Enrolments/Account/Logout";
                options.ExpireTimeSpan = TimeSpan.FromDays(14);
                options.SlidingExpiration = true;

                // The below code intercepts any redirect to the login page from an /Enrolments/Account route and removes the
                // returnUrl query string parameter. This is to prevent the user from being redirected to the logout page
                // immediately after logging in.
                var defaultRedirectToLogin = options.Events.OnRedirectToLogin;
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.Request.Path.StartsWithSegments(
                            "/Enrolments/Account", StringComparison.OrdinalIgnoreCase))
                    {
                        context.Response.Redirect(context.Options.LoginPath);
                        return Task.CompletedTask;
                    }

                    return defaultRedirectToLogin(context);
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

        return services;
    }

    public static IServiceCollection AddConstellationAuth(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddClaimsPrincipalFactory<CustomUserPropertiesClaimsFactory>()
            .AddEntityFrameworkStores<ConstellationDbContext>()
            .AddDefaultTokenProviders()
            .AddPasswordlessLoginProvider();

        services.AddFido2(options =>
        {
            options.ServerDomain = configuration["Fido2:ServerDomain"];
            options.ServerName = "Constellation";
            options.Origins = configuration.GetSection("Fido2:Origins")
                .Get<HashSet<string>>();
        });

        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;
            options.User.RequireUniqueEmail = true;
        });

        services
            .AddAuthorization(opt => 
                opt.AddApplicationPolicies()
                    .AddEnrolmentsPolicies())
            .AddAuthorizationPolicies();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "Constellation.Identity";
            options.ExpireTimeSpan = TimeSpan.FromMinutes(90);
            options.SlidingExpiration = true;
            options.LoginPath = new PathString("/Auth/Login");
            options.LogoutPath = new PathString("/Auth/Logout");

            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        services
            .AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
            })
            .AddOpenIdConnect(options =>
            {
#if DEBUG
                options.RequireHttpsMetadata = false;
#endif
                var oidcConfig = configuration.GetSection("OpenIDConnectSettings");

                options.Authority = oidcConfig["Authority"];
                options.ClientId = oidcConfig["ClientId"];
                options.ClientSecret = oidcConfig["ClientSecret"];
                options.CallbackPath = "/signin-oidc";
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.SaveTokens = true;
                options.GetClaimsFromUserInfoEndpoint = true;
                options.Events = new OpenIdConnectEvents
                {
                    OnTokenValidated = async context =>
                    {
                        await IdentityHelpers.SyncUserWithIdentity(context);
                        IdentityHelpers.UpdateKnownUserSession(context);
                    },
                    OnRedirectToIdentityProvider = context =>
                    {
                        // Pull the hint from wherever it's available to you at
                        // challenge time — query string, TempData, a known claim, etc.
                        string? loginHint = context.Properties.Items.TryGetValue("login_hint", out var hint)
                            ? hint
                            : null;

                        if (!string.IsNullOrWhiteSpace(loginHint))
                        {
                            context.ProtocolMessage.LoginHint = loginHint;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }
}