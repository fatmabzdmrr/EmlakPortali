using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class ListingPhotoRepository : GenericRepository<ListingPhoto>
    {
        public ListingPhotoRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<ListingPhoto>> GetByListingAsync(int listingId)
        {
            return await _context.ListingPhotos.Where(p => p.ListingId == listingId)
                .OrderBy(p => p.DisplayOrder).ToListAsync();
        }

        // Seçilen fotoğrafı kapak yapar, aynı ilanın diğer fotoğraflarının kapak işaretini kaldırır.
        public async Task SetCoverAsync(int listingId, int photoId)
        {
            var photos = await _context.ListingPhotos.Where(p => p.ListingId == listingId).ToListAsync();
            foreach (var p in photos) p.IsCover = p.Id == photoId;
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetNextOrderAsync(int listingId)
        {
            var max = await _context.ListingPhotos.Where(p => p.ListingId == listingId)
                .MaxAsync(p => (int?)p.DisplayOrder);
            return (max ?? 0) + 1;
        }
    }
}
