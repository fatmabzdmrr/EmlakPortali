namespace EmlakPortali.Models
{
    // İlan arama ölçütleri. Veri tabanı tablosu değildir (DbSet tanımlanmaz).
    // Repository katmanı yalnızca Models katmanını tanısın diye ViewModel yerine bu sınıf kullanılır:
    // Controller, formdan gelen ListingFilterModel'i ToQuery() ile bu sınıfa çevirip ListingRepository.SearchAsync'e verir.
    public class ListingQuery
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
    }
}
