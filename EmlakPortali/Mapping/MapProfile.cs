using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Mapping
{
    // AutoMapper eşlemeleri (hocanın MapProfile sınıfı). Program.cs'te AddAutoMapper ile bu assembly taranır.
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Category, CategoryModel>()
                .ForMember(d => d.ListingCount, o => o.Ignore());
            CreateMap<CategoryModel, Category>()
                .ForMember(d => d.Listings, o => o.Ignore())
                .ForMember(d => d.Slug, o => o.Ignore());

            CreateMap<ListingPhoto, ListingPhotoModel>().ReverseMap()
                .ForMember(d => d.Listing, o => o.Ignore());

            // Entity -> ViewModel: kategori adı ve kapak fotoğrafı düzleştirilir.
            CreateMap<Listing, ListingModel>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.Category != null ? s.Category.Slug : null))
                .ForMember(d => d.CategoryKind, o => o.MapFrom(s => s.Category != null ? s.Category.Kind : PropertyKind.Konut))
                .ForMember(d => d.CoverPhoto, o => o.MapFrom(s => s.Photos.Where(p => p.IsCover).Select(p => p.FilePath).FirstOrDefault()
                                                                ?? s.Photos.OrderBy(p => p.DisplayOrder).Select(p => p.FilePath).FirstOrDefault()))
                .ForMember(d => d.PhotoCount, o => o.MapFrom(s => s.Photos.Count))
                .ForMember(d => d.Photos, o => o.MapFrom(s => s.Photos.OrderBy(p => p.DisplayOrder)))
                .ForMember(d => d.PhotoFiles, o => o.Ignore());

            // ViewModel -> Entity: kimlik, ilan no, sayaç ve ilişkiler formdan değiştirilemez.
            CreateMap<ListingModel, Listing>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ListingNo, o => o.Ignore())
                .ForMember(d => d.ViewCount, o => o.Ignore())
                .ForMember(d => d.Created, o => o.Ignore())
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.Photos, o => o.Ignore())
                .ForMember(d => d.Favorites, o => o.Ignore())
                .ForMember(d => d.Requests, o => o.Ignore())
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Price, o => o.MapFrom(s => s.Price ?? 0))
                .ForMember(d => d.GrossArea, o => o.MapFrom(s => s.GrossArea ?? 0))
                .ForMember(d => d.CategoryId, o => o.MapFrom(s => s.CategoryId ?? 0))
                .ForMember(d => d.ListingType, o => o.MapFrom(s => s.ListingType ?? ListingType.Satilik));

            CreateMap<ListingRequest, RequestModel>()
                .ForMember(d => d.ListingTitle, o => o.MapFrom(s => s.Listing != null ? s.Listing.Title : null))
                .ForMember(d => d.ListingNo, o => o.MapFrom(s => s.Listing != null ? s.Listing.ListingNo : null))
                .ForMember(d => d.ListingStatus, o => o.MapFrom(s => s.Listing != null ? s.Listing.Status : ListingStatus.Aktif))
                .ForMember(d => d.ListingPrice, o => o.MapFrom(s => s.Listing != null ? s.Listing.Price : 0))
                .ForMember(d => d.ListingCover, o => o.MapFrom(s => s.Listing != null ? s.Listing.Photos.Where(p => p.IsCover).Select(p => p.FilePath).FirstOrDefault() : null))
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.AppUser != null ? s.AppUser.FullName : null))
                .ForMember(d => d.UserEmail, o => o.MapFrom(s => s.AppUser != null ? s.AppUser.Email : null));
            CreateMap<RequestModel, ListingRequest>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.AppUserId, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.RequestType, o => o.Ignore())
                .ForMember(d => d.AdminNote, o => o.Ignore())
                .ForMember(d => d.RespondedAt, o => o.Ignore())
                .ForMember(d => d.Listing, o => o.Ignore())
                .ForMember(d => d.AppUser, o => o.Ignore());

            CreateMap<Comment, CommentModel>()
                .ForMember(d => d.ListingTitle, o => o.MapFrom(s => s.Listing != null ? s.Listing.Title : null))
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.AppUser != null ? s.AppUser.FullName : null))
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.AppUser != null ? s.AppUser.UserName : null));
            CreateMap<CommentModel, Comment>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.AppUserId, o => o.Ignore())
                .ForMember(d => d.Listing, o => o.Ignore())
                .ForMember(d => d.AppUser, o => o.Ignore());

            CreateMap<Notification, NotificationModel>();

            // İletişim mesajları: formdan gelen modelde Id/tarih/okundu bilgisi dikkate alınmaz.
            CreateMap<ContactMessage, ContactMessageModel>();
            CreateMap<ContactMessageModel, ContactMessage>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Created, o => o.Ignore())
                .ForMember(d => d.Updated, o => o.Ignore())
                .ForMember(d => d.IsRead, o => o.Ignore())
                .ForMember(d => d.ReadAt, o => o.Ignore())
                .ForMember(d => d.AppUserId, o => o.Ignore())
                .ForMember(d => d.AppUser, o => o.Ignore());

            CreateMap<AppUser, UserModel>()
                .ForMember(d => d.Password, o => o.Ignore())
                .ForMember(d => d.Roles, o => o.Ignore())
                .ForMember(d => d.IsLockedOut, o => o.MapFrom(s => s.LockoutEnd.HasValue && s.LockoutEnd > DateTimeOffset.Now));
            CreateMap<AppUser, ProfileModel>()
                .ForMember(d => d.FavoriteCount, o => o.Ignore())
                .ForMember(d => d.RequestCount, o => o.Ignore())
                .ForMember(d => d.CommentCount, o => o.Ignore());

            CreateMap<AppRole, RoleModel>()
                .ForMember(d => d.UserCount, o => o.Ignore());
        }
    }
}
