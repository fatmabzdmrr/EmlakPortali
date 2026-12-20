using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Üye kayıt formu (hocanın RegisterModel sınıfı).
    public class RegisterModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı soyadı giriniz!")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Adı soyadı 3-100 karakter olmalıdır!")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı adı giriniz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-30 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9._-]+$", ErrorMessage = "Kullanıcı adı yalnızca harf, rakam, nokta, tire ve alt çizgi içerebilir (Türkçe karakter kullanmayınız)!")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-posta giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz!")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Telefon")]
        [RegularExpression(@"^0?5\d{2}\s?\d{3}\s?\d{2}\s?\d{2}$", ErrorMessage = "Telefon numarasını 05XX XXX XX XX biçiminde giriniz!")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Parola Tekrar")]
        [Required(ErrorMessage = "Parola tekrarını giriniz!")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor!")]
        public string PasswordConfirm { get; set; } = string.Empty;
    }
}
