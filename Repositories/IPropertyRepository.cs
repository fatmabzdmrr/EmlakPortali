using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public interface IPropertyRepository
    {
        List<Property> GetAll();
        Property? GetById(int id);
        void Add(Property property);
        void Update(Property property);
        void Delete(int id);
        List<Property> Search(
    string? keyword,
    int? categoryId,
    string? city,
    string? district,
    string? listingType,
    decimal? minPrice,
    decimal? maxPrice);
    }
}