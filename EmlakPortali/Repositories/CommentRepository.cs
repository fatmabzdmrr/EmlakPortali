using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class CommentRepository : GenericRepository<Comment>
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Comment>> GetApprovedByListingAsync(int listingId)
        {
            return await _context.Comments.AsNoTracking()
                .Where(c => c.ListingId == listingId && c.Status == CommentStatus.Onaylandi)
                .Include(c => c.AppUser)
                .OrderByDescending(c => c.Created).ToListAsync();
        }

        public async Task<List<Comment>> GetUserCommentsForListingAsync(string userId, int listingId)
        {
            return await _context.Comments.AsNoTracking()
                .Where(c => c.ListingId == listingId && c.AppUserId == userId && c.Status != CommentStatus.Onaylandi)
                .Include(c => c.AppUser)
                .OrderByDescending(c => c.Created).ToListAsync();
        }

        public async Task<List<Comment>> GetAllWithDetailsAsync(CommentStatus? status)
        {
            var q = _context.Comments.AsNoTracking()
                .Include(c => c.Listing).Include(c => c.AppUser).AsQueryable();
            if (status.HasValue) q = q.Where(c => c.Status == status.Value);
            return await q.OrderByDescending(c => c.Created).ToListAsync();
        }
    }
}
