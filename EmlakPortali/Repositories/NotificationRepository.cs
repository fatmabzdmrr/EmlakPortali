using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class NotificationRepository : GenericRepository<Notification>
    {
        public NotificationRepository(AppDbContext context) : base(context)
        {
        }

        // Editör yalnızca ilan ve yorum bildirimlerini görür (yeni üye, talep ve iletişim mesajı bildirimleri kişisel veri içerir).
        public static bool IsEditorVisible(string? url) =>
            url != null && (url.StartsWith("/CommentAdmin") || url.StartsWith("/Property"));

        // editorOnly = true ise yalnızca editörün görebileceği bildirimler sorgulanır.
        private IQueryable<Notification> Visible(bool editorOnly)
        {
            var q = _context.Notifications.AsQueryable();
            if (editorOnly) q = q.Where(n => n.Url != null && (n.Url.StartsWith("/CommentAdmin") || n.Url.StartsWith("/Property")));
            return q;
        }

        public async Task<List<Notification>> GetLatestAsync(int count, bool editorOnly = false)
        {
            return await Visible(editorOnly).AsNoTracking()
                .OrderByDescending(n => n.Created).Take(count).ToListAsync();
        }

        public async Task<int> CountUnreadAsync(bool editorOnly = false)
        {
            return await Visible(editorOnly).CountAsync(n => !n.IsRead);
        }

        public async Task MarkAllReadAsync(bool editorOnly = false)
        {
            await Visible(editorOnly).Where(n => !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }
    }
}
