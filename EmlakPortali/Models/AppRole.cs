using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Models
{
    // ASP.NET Core Identity rolü (AspNetRoles). Sistem rolleri: Admin ve Uye.
    public class AppRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}
