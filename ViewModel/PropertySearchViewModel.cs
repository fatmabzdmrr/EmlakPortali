using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    public class PropertySearchViewModel
    {
        public string? Keyword { get; set; }

        public int? CategoryId { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        public string? ListingType { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public List<Property> Properties { get; set; }
            = new List<Property>();

        public List<Category> Categories { get; set; }
            = new List<Category>();
    }
}
