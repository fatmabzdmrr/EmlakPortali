namespace EmlakPortali.Models
{
    // Satın alma / kiralama talebi. Talep, satışın veya kiralamanın tamamlandığı anlamına gelmez;
    // yönetici inceleyip onaylar veya reddeder. İlan durumu ayrıca güncellenir.
    public class ListingRequest : BaseEntity
    {
        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;

        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;

        public RequestType RequestType { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Beklemede;

        public string Message { get; set; } = string.Empty;
        public string? Phone { get; set; } // isteğe bağlı (demo sitede gerçek numara istenmez)
        public DateTime? PreferredDate { get; set; }

        public string? AdminNote { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
