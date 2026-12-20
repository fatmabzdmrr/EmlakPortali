using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    // İletişim mesajları için GenericRepository'den türetilen repository (hocanın mimarisi).
    public class ContactMessageRepository : GenericRepository<ContactMessage>
    {
        public ContactMessageRepository(AppDbContext context) : base(context)
        {
        }

        // Okunma durumuna göre filtrelenmiş, en yeni mesaj en üstte olacak şekilde listeler.
        public async Task<List<ContactMessage>> GetListAsync(bool? isRead)
        {
            var q = _context.ContactMessages.AsNoTracking().AsQueryable();
            if (isRead.HasValue) q = q.Where(m => m.IsRead == isRead.Value);
            return await q.OrderByDescending(m => m.Created).ToListAsync();
        }

        // Aynı e-posta adresinden son birkaç dakika içinde gönderilen mesaj sayısı (basit kötüye kullanım sınırı).
        public async Task<int> CountRecentAsync(string email, TimeSpan period)
        {
            var since = DateTime.Now - period;
            return await _context.ContactMessages.CountAsync(m => m.Email == email && m.Created >= since);
        }
    }
}
