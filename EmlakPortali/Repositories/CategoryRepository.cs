using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Category>> GetOrderedAsync(bool onlyActive)
        {
            var query = _context.Categories.AsQueryable();
            if (onlyActive) query = query.Where(c => c.IsActive);
            return await query.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync();
        }

        // Kategori adı -> aktif ilan sayısı (ana sayfa ve yönetici paneli için)
        public async Task<Dictionary<int, int>> GetActiveListingCountsAsync()
        {
            return await _context.Listings
                .Where(l => l.Status == ListingStatus.Aktif)
                .GroupBy(l => l.CategoryId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);
        }

        // Kategori Id -> ilan sayısı (her durumdaki ilanlar; yönetici kategori listesi için)
        public async Task<Dictionary<int, int>> GetListingCountsAsync()
        {
            return await _context.Listings
                .GroupBy(l => l.CategoryId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);
        }

        // Bir kategorideki ilan sayısı (silme onay sayfası için)
        public async Task<int> CountListingsAsync(int categoryId)
        {
            return await _context.Listings.CountAsync(l => l.CategoryId == categoryId);
        }

        // Sıralı kategori adı ve ilan sayısı (yönetici paneli kategori dağılımı için)
        public async Task<List<(string Name, int Count)>> GetNameAndListingCountsAsync()
        {
            var rows = await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new { c.Name, Count = c.Listings.Count })
                .ToListAsync();
            return rows.Select(r => (r.Name, r.Count)).ToList();
        }

        public async Task<bool> HasListingsAsync(int categoryId)
        {
            return await _context.Listings.AnyAsync(l => l.CategoryId == categoryId);
        }

        public async Task<Category?> GetBySlugAsync(string slug)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Slug == slug);
        }
    }
}
