using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    // Hocanın BaseModel yaklaşımı: ViewModel'lerde ortak alanlar.
    public class BaseModel
    {
        public int Id { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma")]
        public DateTime Created { get; set; }

        [Display(Name = "Güncellenme")]
        public DateTime Updated { get; set; }
    }
}
