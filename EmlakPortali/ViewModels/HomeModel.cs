namespace EmlakPortali.ViewModels
{
    public class HomeModel
    {
        public List<ListingModel> Featured { get; set; } = new();
        public List<ListingModel> Latest { get; set; } = new();
        public List<CategoryModel> Categories { get; set; } = new();
        public List<string> Cities { get; set; } = new();
        public int ActiveCount { get; set; }
        public int SaleCount { get; set; }
        public int RentCount { get; set; }
        public int CityCount { get; set; }
        public string? HeroPhoto { get; set; }
        public HashSet<int> FavoriteIds { get; set; } = new();
    }
}
