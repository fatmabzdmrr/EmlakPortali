using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Favorilerim: her kullanıcı yalnızca kendi favorilerini görür ve değiştirir.
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ListingRepository _listingRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public FavoriteController(FavoriteRepository favoriteRepository, ListingRepository listingRepository, UserManager<AppUser> userManager, IMapper mapper)
        {
            _favoriteRepository = favoriteRepository;
            _listingRepository = listingRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var favorites = await _favoriteRepository.GetByUserAsync(userId);
            var models = _mapper.Map<List<ListingModel>>(favorites.Select(f => f.Listing).ToList());
            return View(models);
        }

        // jQuery AJAX ile çağrılır: favoriye ekler veya çıkarır, JSON döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int listingId)
        {
            var userId = _userManager.GetUserId(User)!;
            if (!await _listingRepository.AnyAsync(l => l.Id == listingId))
                return Json(new ResultModel { Status = false, Message = "İlan bulunamadı!" });

            var existing = await _favoriteRepository.FindAsync(userId, listingId);
            if (existing != null)
            {
                await _favoriteRepository.DeleteAsync(existing.Id);
                var c1 = await _favoriteRepository.CountAsync(f => f.AppUserId == userId);
                return Json(new ResultModel { Status = true, Message = "İlan favorilerinizden çıkarıldı.", Data = new { isFavorite = false, count = c1 } });
            }

            try
            {
                await _favoriteRepository.AddAsync(new Favorite { AppUserId = userId, ListingId = listingId });
            }
            catch (DbUpdateException)
            {
                // Benzersiz indeks: aynı ilan iki kez eklenemez (çift tıklama vb.).
                return Json(new ResultModel { Status = true, Message = "İlan zaten favorilerinizde.", Data = new { isFavorite = true } });
            }
            var c2 = await _favoriteRepository.CountAsync(f => f.AppUserId == userId);
            return Json(new ResultModel { Status = true, Message = "İlan favorilerinize eklendi.", Data = new { isFavorite = true, count = c2 } });
        }
    }
}
