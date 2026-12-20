using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori adı giriniz!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Kategori adı 2-50 karakter olmalıdır!")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "URL Adı (slug)")]
        [StringLength(60, ErrorMessage = "URL adı en fazla 60 karakter olmalıdır!")]
        [RegularExpression("^[a-z0-9-]*$", ErrorMessage = "URL adı yalnızca küçük harf, rakam ve tire içerebilir!")]
        public string? Slug { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olmalıdır!")]
        public string? Description { get; set; }

        [Display(Name = "İkon (Font Awesome)")]
        [Required(ErrorMessage = "İkon giriniz!")]
        [StringLength(40, ErrorMessage = "İkon adı en fazla 40 karakter olmalıdır!")]
        public string Icon { get; set; } = "fa-home";

        [Display(Name = "Mülk Türü")]
        public PropertyKind Kind { get; set; } = PropertyKind.Konut;

        [Display(Name = "Sıra")]
        [Range(0, 999, ErrorMessage = "Sıra 0-999 arasında olmalıdır!")]
        public int DisplayOrder { get; set; }

        public int ListingCount { get; set; }
    }
}
