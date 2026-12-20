using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // İletişim formu ve yönetici "Mesajlar" ekranı için ViewModel (Data Annotations ile Türkçe doğrulama).
    public class ContactMessageModel : BaseModel
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Adınızı giriniz!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2-50 karakter olmalıdır!")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyadınızı giriniz!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad 2-50 karakter olmalıdır!")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "E-posta")]
        [Required(ErrorMessage = "E-posta adresinizi giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Konu")]
        [Required(ErrorMessage = "Konu giriniz!")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "Konu 3-120 karakter olmalıdır!")]
        public string Subject { get; set; } = string.Empty;

        [Display(Name = "Mesaj")]
        [Required(ErrorMessage = "Mesajınızı yazınız!")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Mesaj 10-2000 karakter olmalıdır!")]
        public string Message { get; set; } = string.Empty;

        // Otomatik gönderim yapan botlar için gizli alan (insanlar görmez, doldurulursa mesaj kaydedilmez).
        public string? Website { get; set; }

        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
}
