namespace EmlakPortali.Models
{
    // Emlak ilanı (vize projesindeki Property sınıfının genişletilmiş hâli).
    public class Listing : BaseEntity
    {
        public string ListingNo { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public ListingType ListingType { get; set; }
        public ListingStatus Status { get; set; } = ListingStatus.Aktif;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Konum
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? NearbyPlaces { get; set; }

        // Ölçüler ve yapı bilgileri (arsada boş kalabilen alanlar nullable)
        public int GrossArea { get; set; }
        public int? NetArea { get; set; }
        public string? RoomCount { get; set; }
        public int? BathroomCount { get; set; }
        public int? BuildingAge { get; set; }
        public string? FloorInfo { get; set; }
        public int? TotalFloors { get; set; }
        public string? HeatingType { get; set; }

        // Özellikler
        public bool HasBalcony { get; set; }
        public bool HasGarden { get; set; }
        public bool HasParking { get; set; }
        public bool HasElevator { get; set; }
        public bool IsFurnished { get; set; }
        public bool InComplex { get; set; }
        public bool HasPool { get; set; }
        public bool HasSecurity { get; set; }

        // Ücret ve tapu bilgileri
        public decimal? Dues { get; set; }
        public decimal? Deposit { get; set; }
        public string? DeedStatus { get; set; }
        public string? ZoningStatus { get; set; }

        public bool IsFeatured { get; set; }
        public int ViewCount { get; set; }

        public List<ListingPhoto> Photos { get; set; } = new();
        public List<Favorite> Favorites { get; set; } = new();
        public List<ListingRequest> Requests { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
    }
}
