using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    public class CommentModel : BaseModel
    {
        [Required(ErrorMessage = "İlan bilgisi bulunamadı!")]
        public int ListingId { get; set; }
        public string? ListingTitle { get; set; }
        public string? UserFullName { get; set; }
        public string? UserName { get; set; }

        [Display(Name = "Yorumunuz")]
        [Required(ErrorMessage = "Yorum giriniz!")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Yorum 5-1000 karakter olmalıdır!")]
        public string Content { get; set; } = string.Empty;

        public CommentStatus Status { get; set; }
    }
}
