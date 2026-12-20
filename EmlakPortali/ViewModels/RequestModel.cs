using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // Satın alma / kiralama talebi ViewModel'i
    public class RequestModel : BaseModel
    {
        [Required(ErrorMessage = "İlan bilgisi bulunamadı!")]
        public int ListingId { get; set; }
        public string? ListingTitle { get; set; }
        public string? ListingNo { get; set; }
        public string? ListingCover { get; set; }
        public ListingStatus ListingStatus { get; set; }
        public decimal ListingPrice { get; set; }

        public string? AppUserId { get; set; }
        public string? UserFullName { get; set; }
        public string? UserEmail { get; set; }

        public RequestType RequestType { get; set; }
        public RequestStatus Status { get; set; }

        [Display(Name = "Mesajınız")]
        [Required(ErrorMessage = "Talebinizle ilgili kısa bir mesaj yazınız!")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Mesaj 10-1000 karakter olmalıdır!")]
        public string Message { get; set; } = string.Empty;

        // Demo sitede gerçek numara istenmediği için telefon isteğe bağlıdır; girilirse biçimi kontrol edilir.
        [Display(Name = "Telefon")]
        [RegularExpression(@"^0?5\d{2}\s?\d{3}\s?\d{2}\s?\d{2}$", ErrorMessage = "Telefon numarasını 05XX XXX XX XX biçiminde giriniz!")]
        public string? Phone { get; set; }

        [Display(Name = "Tercih Edilen Görüşme Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? PreferredDate { get; set; }

        [Display(Name = "Yönetici Notu")]
        public string? AdminNote { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
