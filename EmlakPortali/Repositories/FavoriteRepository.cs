using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class FavoriteRepository : GenericRepository<Favorite>
    {
        public FavoriteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Favorite>> GetByUserAsync(string userId)
        {
            return await _context.Favorites.AsNoTracking()
                .Where(f => f.AppUserId == userId)
                .Include(f => f.Listing).ThenInclude(l => l.Category)
                .Include(f => f.Listing).ThenInclude(l => l.Photos.Where(p => p.IsCover))
                .OrderByDescending(f => f.Created)
                .ToListAsync();
        }

        public async Task<Favorite?> FindAsync(string userId, int listingId)
        {
            return await _context.Favorites.FirstOrDefaultAsync(f => f.AppUserId == userId && f.ListingId == listingId);
        }

        public async Task<HashSet<int>> GetListingIdsAsync(string userId)
        {
            var ids = await _context.Favorites.Where(f => f.AppUserId == userId).Select(f => f.ListingId).ToListAsync();
            return ids.ToHashSet();
        }
    }
}
