using EmlakPortali.Data;
using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly AppDbContext _context;

        public PropertyRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Property> GetAll()
        {
            return _context.Properties
                .Include(p => p.Category)
                .ToList();
        }

        public Property? GetById(int id)
        {
            return _context.Properties
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);
        }

        public void Add(Property property)
        {
            _context.Properties.Add(property);
            _context.SaveChanges();
        }

        public void Update(Property property)
        {
            _context.Properties.Update(property);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var property = _context.Properties.Find(id);

            if (property != null)
            {
                _context.Properties.Remove(property);
                _context.SaveChanges();
            }
        }

        public List<Property> Search(
        string? keyword,
        int? categoryId,
        string? city,
        string? district,
        string? listingType,
        decimal? minPrice,
        decimal? maxPrice)
        {
            var query = _context.Properties
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p =>
                    p.Title.Contains(keyword));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                query = query.Where(p =>
                    p.City.Contains(city));
            }

            if (!string.IsNullOrWhiteSpace(district))
            {
                query = query.Where(p =>
                    p.District.Contains(district));
            }

            if (!string.IsNullOrWhiteSpace(listingType))
            {
                query = query.Where(p =>
                    p.ListingType == listingType);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p =>
                    p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p =>
                    p.Price <= maxPrice.Value);
            }

            return query.ToList();
        }
    }
}
    