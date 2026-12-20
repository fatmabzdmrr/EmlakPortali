namespace EmlakPortali.Models
{
    public class ListingPhoto : BaseEntity
    {
        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;

        // wwwroot altındaki göreli yol (ör. img/ilanlar/villa-konyaalti/01.jpg)
        public string FilePath { get; set; } = string.Empty;
        public string? Caption { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsCover { get; set; }

        // Örnek ilan fotoğraflarının kaynağı / lisansı (yönetici yüklemelerinde boş).
        public string? Credit { get; set; }
    }
}
