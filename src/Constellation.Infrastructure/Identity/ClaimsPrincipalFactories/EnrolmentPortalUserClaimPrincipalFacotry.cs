namespace Constellation.Infrastructure.Identity.ClaimsPrincipalFactories;

using Application.Models.Auth;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

public sealed class EnrolmentPortalUserClaimPrincipalFactory : UserClaimsPrincipalFactory<EnrolmentUser>
{
    private readonly UserManager<EnrolmentUser> _userManager;
    private readonly IOptions<IdentityOptions> _optionsAccessor;

    public EnrolmentPortalUserClaimPrincipalFactory(
        UserManager<EnrolmentUser> userManager, 
        IOptions<IdentityOptions> optionsAccessor) 
        : base(userManager, optionsAccessor)
    {
        _userManager = userManager;
        _optionsAccessor = optionsAccessor;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(EnrolmentUser user)
    {
        ClaimsIdentity identity = await base.GenerateClaimsAsync(user);

        List<Claim> permissionClaims = identity.FindAll(AuthClaimType.Permission).ToList();

        foreach (Claim claim in permissionClaims)
            identity.RemoveClaim(claim);

        identity.AddClaims([
            new Claim(ClaimTypes.GivenName, user.Name.PreferredName),
            new Claim(ClaimTypes.Surname, user.Name.LastName)
        ]);

        return identity;
    }
}
