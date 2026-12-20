namespace EmlakPortali.Models
{
    // İletişim formundan gönderilen mesajlar. Mesajlar yalnızca veri tabanına kaydedilir;
    // e-posta, SMTP veya harici bir servis kullanılmaz. Yönetici panelindeki "Mesajlar" bölümünde okunur.
    public class ContactMessage : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }

        // Mesajı gönderen oturum açmış bir üyeyse (isteğe bağlı) kullanıcı Id'si saklanır.
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}
