using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // Yöneticinin talep durumunu güncelleme formu.
    public class RequestStatusModel
    {
        [Required(ErrorMessage = "Talep bilgisi bulunamadı!")] public int Id { get; set; }

        [Display(Name = "Talep Durumu")]
        [Required(ErrorMessage = "Durum seçiniz!")]
        public RequestStatus Status { get; set; }

        [Display(Name = "Yönetici Notu")]
        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olmalıdır!")]
        public string? AdminNote { get; set; }

        [Display(Name = "İlan durumunu da güncelle")]
        public ListingStatus? NewListingStatus { get; set; }
    }
}
