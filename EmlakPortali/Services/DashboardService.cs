using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Services
{
    // Yönetici paneli istatistiklerini repository'ler üzerinden gerçek kayıtlardan hesaplar.
    public class DashboardService
    {
        private readonly ListingRepository _listings;
        private readonly CategoryRepository _categories;
        private readonly ListingRequestRepository _requests;
        private readonly CommentRepository _comments;
        private readonly FavoriteRepository _favorites;
        private readonly NotificationRepository _notifications;
        private readonly ContactMessageRepository _messages;
        private readonly UserManager<AppUser> _userManager;

        public DashboardService(ListingRepository listings, CategoryRepository categories, ListingRequestRepository requests,
            CommentRepository comments, FavoriteRepository favorites, NotificationRepository notifications, ContactMessageRepository messages,
            UserManager<AppUser> userManager)
        {
            _listings = listings;
            _categories = categories;
            _requests = requests;
            _comments = comments;
            _favorites = favorites;
            _notifications = notifications;
            _messages = messages;
            _userManager = userManager;
        }

        // editorView = true: okunmamış bildirim sayısı yalnızca editörün görebildiği bildirimlerden hesaplanır.
        public async Task<DashboardModel> GetStatsAsync(bool editorView = false)
        {
            var m = new DashboardModel
            {
                TotalListings = await _listings.CountAsync(),
                ActiveListings = await _listings.CountAsync(l => l.Status == ListingStatus.Aktif),
                PassiveListings = await _listings.CountAsync(l => l.Status == ListingStatus.Pasif),
                SaleListings = await _listings.CountAsync(l => l.ListingType == ListingType.Satilik),
                RentListings = await _listings.CountAsync(l => l.ListingType == ListingType.Kiralik),
                SoldListings = await _listings.CountAsync(l => l.Status == ListingStatus.Satildi),
                RentedListings = await _listings.CountAsync(l => l.Status == ListingStatus.Kiralandi),
                CategoryCount = await _categories.CountAsync(),
                UserCount = await _userManager.Users.CountAsync(), // kullanıcılar Identity UserManager üzerinden sayılır
                PendingRequests = await _requests.CountAsync(r => r.Status == RequestStatus.Beklemede),
                TotalRequests = await _requests.CountAsync(),
                PendingComments = await _comments.CountAsync(c => c.Status == CommentStatus.Beklemede),
                TotalFavorites = await _favorites.CountAsync(),
                UnreadNotifications = await _notifications.CountUnreadAsync(editorView),
                UnreadMessages = await _messages.CountAsync(m => !m.IsRead),
                TotalMessages = await _messages.CountAsync()
            };

            m.CategoryStats = (await _categories.GetNameAndListingCountsAsync())
                .Select(c => new CategoryStat { Name = c.Name, Count = c.Count })
                .ToList();
            return m;
        }
    }
}
