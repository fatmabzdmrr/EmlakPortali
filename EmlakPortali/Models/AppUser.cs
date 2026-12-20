using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Models
{
    // ASP.NET Core Identity kullanıcısı. AspNetUsers tablosuna ek alanlar ekler.
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? City { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;

        public List<Favorite> Favorites { get; set; } = new();
        public List<ListingRequest> Requests { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
    }
}
