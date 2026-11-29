using Microsoft.EntityFrameworkCore;
namespace EmlakPortali.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";

        [Precision(18, 2)]
        public decimal Price { get; set; }
        public string City { get; set; } = "";
        public string District { get; set; } = "";
        public string Address { get; set; } = "";
        public int SquareMeters { get; set; }
        public string RoomCount { get; set; } = "";
        public string ListingType { get; set; } = "";
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
