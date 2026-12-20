using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Oturum açma formu (hocanın LoginModel sınıfı; e-posta ile giriş ve dönüş adresi eklendi).
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı veya E-Posta")]
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta giriniz!")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool KeepMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
