namespace EmlakPortali.ViewModels
{
    public class ListingDetailModel
    {
        public ListingModel Listing { get; set; } = new();
        public List<CommentModel> Comments { get; set; } = new();
        public List<CommentModel> MyPendingComments { get; set; } = new();
        public List<ListingModel> Similar { get; set; } = new();
        public bool IsFavorite { get; set; }
        public bool HasPendingRequest { get; set; }
        public RequestModel NewRequest { get; set; } = new();
        public CommentModel NewComment { get; set; } = new();
        public HashSet<int> FavoriteIds { get; set; } = new();
    }
}
