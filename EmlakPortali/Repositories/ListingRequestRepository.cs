using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class ListingRequestRepository : GenericRepository<ListingRequest>
    {
        public ListingRequestRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<ListingRequest>> GetByUserAsync(string userId)
        {
            return await _context.ListingRequests.AsNoTracking()
                .Where(r => r.AppUserId == userId)
                .Include(r => r.Listing).ThenInclude(l => l.Photos.Where(p => p.IsCover))
                .OrderByDescending(r => r.Created)
                .ToListAsync();
        }

        public async Task<List<ListingRequest>> GetAllWithDetailsAsync(RequestStatus? status)
        {
            var q = _context.ListingRequests.AsNoTracking()
                .Include(r => r.Listing)
                .Include(r => r.AppUser)
                .AsQueryable();
            if (status.HasValue) q = q.Where(r => r.Status == status.Value);
            return await q.OrderByDescending(r => r.Created).ToListAsync();
        }

        public async Task<ListingRequest?> GetDetailAsync(int id)
        {
            return await _context.ListingRequests
                .Include(r => r.Listing).ThenInclude(l => l.Category)
                .Include(r => r.AppUser)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> HasPendingAsync(string userId, int listingId)
        {
            return await _context.ListingRequests.AnyAsync(r => r.AppUserId == userId && r.ListingId == listingId && r.Status == RequestStatus.Beklemede);
        }
    }
}
