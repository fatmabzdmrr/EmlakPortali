using System.Diagnostics;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly ContactMessageRepository _messageRepository;
        private readonly AdminNotificationService _adminNotifier;
        private readonly UserManager<AppUser> _userManager;
        private readonly INotyfService _notyf;
        private readonly IMapper _mapper;

        public HomeController(ListingRepository listingRepository, CategoryRepository categoryRepository,
            FavoriteRepository favoriteRepository, ContactMessageRepository messageRepository,
            AdminNotificationService adminNotifier, UserManager<AppUser> userManager, INotyfService notyf, IMapper mapper)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _favoriteRepository = favoriteRepository;
            _messageRepository = messageRepository;
            _adminNotifier = adminNotifier;
            _userManager = userManager;
            _notyf = notyf;
            _mapper = mapper;
        }

        // Ana sayfa: vitrin ilanları, kategoriler, son ilanlar ve sayılar veri tabanından gelir.
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetOrderedAsync(onlyActive: true);
            var counts = await _categoryRepository.GetActiveListingCountsAsync();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            foreach (var c in categoryModels) c.ListingCount = counts.TryGetValue(c.Id, out var n) ? n : 0;

            var featured = _mapper.Map<List<ListingModel>>(await _listingRepository.GetFeaturedAsync(6));
            var model = new HomeModel
            {
                Featured = featured,
                Latest = _mapper.Map<List<ListingModel>>(await _listingRepository.GetLatestAsync(8)),
                Categories = categoryModels,
                Cities = await _listingRepository.GetCitiesAsync(),
                ActiveCount = await _listingRepository.CountAsync(l => l.Status == ListingStatus.Aktif),
                SaleCount = await _listingRepository.CountAsync(l => l.Status == ListingStatus.Aktif && l.ListingType == ListingType.Satilik),
                RentCount = await _listingRepository.CountAsync(l => l.Status == ListingStatus.Aktif && l.ListingType == ListingType.Kiralik),
                HeroPhoto = featured.Select(f => f.CoverPhoto).FirstOrDefault(p => p != null)
            };
            model.CityCount = model.Cities.Count;

            var userId = _userManager.GetUserId(User);
            if (userId != null) model.FavoriteIds = await _favoriteRepository.GetListingIdsAsync(userId);
            return View(model);
        }

        // İletişim sayfası. Oturum açmış kullanıcının adı ve e-postası forma önceden yazılır.
        public async Task<IActionResult> Contact()
        {
            var model = new ContactMessageModel();
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var parts = (user.FullName ?? "").Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                model.FirstName = parts.ElementAtOrDefault(0) ?? "";
                model.LastName = parts.ElementAtOrDefault(1) ?? "";
                model.Email = user.Email ?? "";
            }
            return View(model);
        }

        // İletişim formu: mesaj yalnızca veri tabanına kaydedilir (e-posta, SMTP veya harici servis yok),
        // ardından SignalR ile yöneticiye anlık bildirim gönderilir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessageModel model)
        {
            // Gizli alan doldurulduysa gönderen bir bottur: kaydetmeden başarılıymış gibi dönülür.
            if (!string.IsNullOrEmpty(model.Website))
            {
                _notyf.Success("Mesajınız alındı. Teşekkür ederiz!");
                return RedirectToAction(nameof(Contact));
            }

            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim();
            // Aynı adresten 10 dakikada en fazla 3 mesaj (basit kötüye kullanım sınırı).
            if (await _messageRepository.CountRecentAsync(email, TimeSpan.FromMinutes(10)) >= 3)
            {
                ModelState.AddModelError("", "Kısa sürede çok sayıda mesaj gönderdiniz. Lütfen birkaç dakika sonra tekrar deneyiniz!");
                return View(model);
            }

            var message = _mapper.Map<ContactMessage>(model);
            message.FirstName = model.FirstName.Trim();
            message.LastName = model.LastName.Trim();
            message.Email = email;
            message.Subject = model.Subject.Trim();
            message.Message = model.Message.Trim();
            message.AppUserId = _userManager.GetUserId(User);
            await _messageRepository.AddAsync(message);

            var subject = message.Subject.Length > 80 ? message.Subject[..80] + "…" : message.Subject;
            await _adminNotifier.NotifyAsync("Yeni iletişim mesajı", $"{message.FirstName} {message.LastName}: {subject}",
                $"/MessageAdmin/Detail/{message.Id}", "fa-envelope", "info");

            _notyf.Success("Mesajınız alındı. Yönetici en kısa sürede inceleyecektir.");
            return RedirectToAction(nameof(Contact));
        }

        [Route("Home/StatusCode")]
        public IActionResult StatusCodePage(int code)
        {
            ViewBag.Code = code;
            return View("StatusCode");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
