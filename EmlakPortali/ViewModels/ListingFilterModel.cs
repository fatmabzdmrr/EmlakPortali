using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // Arama / gelişmiş filtreleme parametreleri ve sonuçları
    public class ListingFilterModel
    {
        public string? Keyword { get; set; }
        public ListingType? Type { get; set; }
        public int? CategoryId { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinArea { get; set; }
        public int? MaxArea { get; set; }
        public string? RoomCount { get; set; }
        public int? MinBathroom { get; set; }
        public int? MaxBuildingAge { get; set; }
        public string? HeatingType { get; set; }
        public bool HasBalcony { get; set; }
        public bool HasGarden { get; set; }
        public bool HasParking { get; set; }
        public bool HasElevator { get; set; }
        public bool IsFurnished { get; set; }
        public bool InComplex { get; set; }
        public bool HasPool { get; set; }
        public ListingStatus? Status { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;

        // Sonuçlar
        public List<ListingModel> Items { get; set; } = new();
        public int Total { get; set; }
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(Total / (double)PageSize);
        public string PageTitle { get; set; } = "Tüm İlanlar";
        public List<CategoryModel> Categories { get; set; } = new();
        public List<string> Cities { get; set; } = new();
        public HashSet<int> FavoriteIds { get; set; } = new();

        // Repository'ye gönderilecek arama ölçütleri (Models katmanındaki ListingQuery).
        // Geçersiz sayfa numarası burada düzeltilir.
        public ListingQuery ToQuery()
        {
            if (Page < 1) Page = 1;
            return new ListingQuery
            {
                Keyword = Keyword, Type = Type, CategoryId = CategoryId, City = City, District = District,
                MinPrice = MinPrice, MaxPrice = MaxPrice, MinArea = MinArea, MaxArea = MaxArea,
                RoomCount = RoomCount, MinBathroom = MinBathroom, MaxBuildingAge = MaxBuildingAge, HeatingType = HeatingType,
                HasBalcony = HasBalcony, HasGarden = HasGarden, HasParking = HasParking, HasElevator = HasElevator,
                IsFurnished = IsFurnished, InComplex = InComplex, HasPool = HasPool,
                Status = Status, Sort = Sort, Page = Page, PageSize = PageSize
            };
        }
    }
}
