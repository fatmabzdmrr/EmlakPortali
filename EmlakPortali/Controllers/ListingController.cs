using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Ziyaretçilerin ilanları incelediği sayfalar (giriş gerekmez).
    public class ListingController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly CommentRepository _commentRepository;
        private readonly ListingRequestRepository _requestRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public ListingController(ListingRepository listingRepository, CategoryRepository categoryRepository, FavoriteRepository favoriteRepository,
            CommentRepository commentRepository, ListingRequestRepository requestRepository, UserManager<AppUser> userManager, IMapper mapper)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _favoriteRepository = favoriteRepository;
            _commentRepository = commentRepository;
            _requestRepository = requestRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        // /ilanlar  (AJAX isteğinde yalnızca sonuç listesi (partial) döner)
        public Task<IActionResult> Index(ListingFilterModel filter) => BuildListAsync(filter, "Tüm İlanlar");

        // /satilik
        public Task<IActionResult> Satilik(ListingFilterModel filter)
        {
            filter.Type = ListingType.Satilik;
            return BuildListAsync(filter, "Satılık İlanlar");
        }

        // /kiralik
        public Task<IActionResult> Kiralik(ListingFilterModel filter)
        {
            filter.Type = ListingType.Kiralik;
            return BuildListAsync(filter, "Kiralık İlanlar");
        }

        // /kategori/{slug}
        public async Task<IActionResult> Category(string slug, ListingFilterModel filter)
        {
            var category = await _categoryRepository.GetBySlugAsync(slug);
            if (category == null || !category.IsActive) return NotFound();
            filter.CategoryId = category.Id;
            return await BuildListAsync(filter, category.Name + " İlanları");
        }

        private async Task<IActionResult> BuildListAsync(ListingFilterModel filter, string title)
        {
            var (items, total) = await _listingRepository.SearchAsync(filter.ToQuery());
            filter.Items = _mapper.Map<List<ListingModel>>(items);
            filter.Total = total;
            filter.PageTitle = title;
            filter.Categories = _mapper.Map<List<CategoryModel>>(await _categoryRepository.GetOrderedAsync(true));
            filter.Cities = await _listingRepository.GetCitiesAsync();

            var userId = _userManager.GetUserId(User);
            if (userId != null) filter.FavoriteIds = await _favoriteRepository.GetListingIdsAsync(userId);

            // jQuery AJAX isteği ise sayfanın tamamı değil yalnızca sonuçlar döner.
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ListingResults", filter);

            return View("Index", filter);
        }

        // /ilan/{id}/{slug}
        public async Task<IActionResult> Detail(int id)
        {
            var listing = await _listingRepository.GetDetailAsync(id);
            if (listing == null) return NotFound();

            // Pasif ilanları yalnızca yönetici görebilir; satılan/kiralanan ilanlar durum etiketiyle gösterilir.
            if (listing.Status == ListingStatus.Pasif && !User.IsInRole(AppRoles.Admin) && !User.IsInRole(AppRoles.Editor)) return NotFound();

            await _listingRepository.IncreaseViewCountAsync(id);

            var model = new ListingDetailModel
            {
                Listing = _mapper.Map<ListingModel>(listing),
                Comments = _mapper.Map<List<CommentModel>>(await _commentRepository.GetApprovedByListingAsync(id)),
                Similar = _mapper.Map<List<ListingModel>>(await _listingRepository.GetSimilarAsync(listing, 3))
            };
            model.NewRequest.ListingId = id;
            model.NewComment.ListingId = id;

            var userId = _userManager.GetUserId(User);
            if (userId != null)
            {
                var user = await _userManager.GetUserAsync(User);
                model.NewRequest.Phone = user?.PhoneNumber ?? "";
                model.FavoriteIds = await _favoriteRepository.GetListingIdsAsync(userId);
                model.IsFavorite = model.FavoriteIds.Contains(id);
                model.HasPendingRequest = await _requestRepository.HasPendingAsync(userId, id);
                model.MyPendingComments = _mapper.Map<List<CommentModel>>(await _commentRepository.GetUserCommentsForListingAsync(userId, id));
            }
            return View(model);
        }
    }
}
