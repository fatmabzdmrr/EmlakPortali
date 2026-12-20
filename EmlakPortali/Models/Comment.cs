namespace EmlakPortali.Models
{
    // İlan yorumu. Yönetici onaylamadan sitede yayınlanmaz.
    public class Comment : BaseEntity
    {
        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;

        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;

        public string Content { get; set; } = string.Empty;
        public CommentStatus Status { get; set; } = CommentStatus.Beklemede;
    }
}
