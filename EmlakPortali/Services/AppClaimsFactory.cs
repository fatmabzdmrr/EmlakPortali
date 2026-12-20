using System.Security.Claims;
using EmlakPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EmlakPortali.Services
{
    // Oturum çerezine kullanıcının adı soyadını ekler (menülerde gösterilir).
    // Not: Hocanın projesinde her girişte AddClaimAsync çağrıldığı için AspNetUserClaims tablosuna
    // her seferinde yeni satır ekleniyordu. Bu sınıf claim'i yalnızca çereze ekler, veri tabanına yazmaz.
    public class AppClaimsFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName ?? user.UserName ?? ""));
            return identity;
        }
    }
}
