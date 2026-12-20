using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // Yönetici panelinde rol listeleme / ekleme / düzenleme.
    public class RoleModel
    {
        public string? Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol adı giriniz!")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Rol adı 2-30 karakter olmalıdır!")]
        [RegularExpression("^[a-zA-Z0-9]+$", ErrorMessage = "Rol adı yalnızca harf ve rakam içerebilir!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(200, ErrorMessage = "Açıklama en fazla 200 karakter olmalıdır!")]
        public string? Description { get; set; }

        public int UserCount { get; set; }
        public bool IsSystemRole => AppRoles.IsSystem(Name);
    }
}
