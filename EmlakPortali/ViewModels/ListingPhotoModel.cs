namespace EmlakPortali.ViewModels
{
    public class ListingPhotoModel : BaseModel
    {
        public int ListingId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string? Caption { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsCover { get; set; }
        public string? Credit { get; set; }
    }
}
