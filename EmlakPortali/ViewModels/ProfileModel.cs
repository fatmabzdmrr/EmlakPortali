using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Üyenin kendi profil bilgileri (Profilim sayfası).
    public class ProfileModel
    {
        [Display(Name = "Kullanıcı Adı")]
        public string? UserName { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı soyadı giriniz!")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Adı soyadı 3-100 karakter olmalıdır!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [RegularExpression(@"^0?5\d{2}\s?\d{3}\s?\d{2}\s?\d{2}$", ErrorMessage = "Telefon numarasını 05XX XXX XX XX biçiminde giriniz!")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Şehir")]
        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olmalıdır!")]
        public string? City { get; set; }

        public DateTime Created { get; set; }
        public int FavoriteCount { get; set; }
        public int RequestCount { get; set; }
        public int CommentCount { get; set; }
    }
}
