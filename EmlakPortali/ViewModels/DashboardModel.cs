namespace EmlakPortali.ViewModels
{
    // Yönetici paneli istatistikleri (tamamı veri tabanından hesaplanır).
    public class DashboardModel
    {
        public int TotalListings { get; set; }
        public int ActiveListings { get; set; }
        public int PassiveListings { get; set; }
        public int SaleListings { get; set; }
        public int RentListings { get; set; }
        public int SoldListings { get; set; }
        public int RentedListings { get; set; }
        public int CategoryCount { get; set; }
        public int UserCount { get; set; }
        public int PendingRequests { get; set; }
        public int TotalRequests { get; set; }
        public int PendingComments { get; set; }
        public int TotalFavorites { get; set; }
        public int UnreadNotifications { get; set; }
        public int UnreadMessages { get; set; }
        public int TotalMessages { get; set; }
        public List<CategoryStat> CategoryStats { get; set; } = new();
        public List<RequestModel> LatestRequests { get; set; } = new();
        public List<NotificationModel> LatestNotifications { get; set; } = new();
    }
}
