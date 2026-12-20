namespace EmlakPortali.Models
{
    // Yönetici paneli bildirimleri (yeni talep, yeni yorum, yeni üye...).
    public class Notification : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string Icon { get; set; } = "fa-bell";
        public string Color { get; set; } = "primary";
        public bool IsRead { get; set; }
    }
}
