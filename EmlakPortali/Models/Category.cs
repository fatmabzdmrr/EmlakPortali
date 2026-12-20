namespace EmlakPortali.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Icon { get; set; } = "fa-home";
        public PropertyKind Kind { get; set; } = PropertyKind.Konut;
        public int DisplayOrder { get; set; }

        public List<Listing> Listings { get; set; } = new();
    }
}
