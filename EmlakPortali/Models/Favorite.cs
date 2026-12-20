namespace EmlakPortali.Models
{
    // Kullanıcı ile ilan arasındaki çoktan çoğa ilişkinin ara tablosu.
    // (AppUserId, ListingId) çifti benzersizdir: aynı ilan iki kez favorilenemez.
    public class Favorite : BaseEntity
    {
        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;

        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;
    }
}
