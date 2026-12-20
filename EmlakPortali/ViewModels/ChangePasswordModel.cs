using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Parola değiştirme formu.
    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut parolanızı giriniz!")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni parola giriniz!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni parola tekrarını giriniz!")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Parolalar eşleşmiyor!")]
        public string NewPasswordConfirm { get; set; } = string.Empty;
    }
}
