using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Controllers
{
    // Satın alma / kiralama talepleri (üye tarafı). Ödeme veya sepet yoktur.
    [Authorize]
    public class RequestController : Controller
    {
        private readonly ListingRequestRepository _requestRepository;
        private readonly ListingRepository _listingRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly AdminNotificationService _adminNotifier;

        public RequestController(ListingRequestRepository requestRepository, ListingRepository listingRepository, UserManager<AppUser> userManager,
            IMapper mapper, INotyfService notyf, AdminNotificationService adminNotifier)
        {
            _requestRepository = requestRepository;
            _listingRepository = listingRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
            _adminNotifier = adminNotifier;
        }

        // Taleplerim
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var requests = await _requestRepository.GetByUserAsync(userId);
            return View(_mapper.Map<List<RequestModel>>(requests));
        }

        // Taleplerim sayfasındaki "Durumları yenile" (jQuery AJAX) — yalnızca kendi talepleri döner.
        [HttpGet]
        public async Task<IActionResult> MyStatuses()
        {
            var userId = _userManager.GetUserId(User)!;
            var list = await _requestRepository.Where(r => r.AppUserId == userId)
                .Select(r => new { r.Id, Status = (int)r.Status, r.AdminNote, r.RespondedAt })
                .ToListAsync();
            return Json(list.Select(r => new
            {
                id = r.Id,
                status = r.Status,
                statusText = ((RequestStatus)r.Status).GetDisplayName(),
                adminNote = r.AdminNote,
                respondedAt = r.RespondedAt?.ToString("dd.MM.yyyy HH:mm")
            }));
        }

        // İlan detayındaki talep formu (jQuery AJAX ile gönderilir).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new ResultModel { Status = false, Message = string.Join("<br>", errors) });
            }
            if (model.PreferredDate.HasValue && model.PreferredDate.Value.Date < DateTime.Today)
                return Json(new ResultModel { Status = false, Message = "Görüşme tarihi bugünden önce olamaz!" });

            var listing = await _listingRepository.GetByIdAsync(model.ListingId);
            if (listing == null) return Json(new ResultModel { Status = false, Message = "İlan bulunamadı!" });
            if (listing.Status != ListingStatus.Aktif)
                return Json(new ResultModel { Status = false, Message = "Bu ilan artık talep kabul etmemektedir!" });

            var userId = _userManager.GetUserId(User)!;
            if (await _requestRepository.HasPendingAsync(userId, listing.Id))
                return Json(new ResultModel { Status = false, Message = "Bu ilan için beklemede olan bir talebiniz zaten var. Durumunu Taleplerim sayfasından takip edebilirsiniz." });

            var request = _mapper.Map<ListingRequest>(model);
            request.AppUserId = userId;
            request.RequestType = listing.ListingType == ListingType.Satilik ? RequestType.SatinAlma : RequestType.Kiralama;
            request.Status = RequestStatus.Beklemede;
            try
            {
                await _requestRepository.AddAsync(request);
            }
            catch (DbUpdateException)
            {
                return Json(new ResultModel { Status = false, Message = "Bu ilan için beklemede olan bir talebiniz zaten var." });
            }

            var user = await _userManager.GetUserAsync(User);
            await _adminNotifier.NotifyAsync(
                request.RequestType == RequestType.SatinAlma ? "Yeni satın alma talebi" : "Yeni kiralama talebi",
                $"{user?.FullName} - {listing.ListingNo} {listing.Title}",
                $"/RequestAdmin/Detail/{request.Id}", "fa-file-signature", "warning");

            return Json(new ResultModel { Status = true, Message = "Talebiniz alındı. Yönetici incelemesinden sonra durumunu Taleplerim sayfasından takip edebilirsiniz." });
        }

        // Üye, yalnızca kendi "Beklemede" talebini iptal edebilir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var request = await _requestRepository.GetByIdAsync(id);
            if (request == null || request.AppUserId != userId)
                return Json(new ResultModel { Status = false, Message = "Talep bulunamadı!" });
            if (request.Status != RequestStatus.Beklemede)
                return Json(new ResultModel { Status = false, Message = "Yalnızca beklemedeki talepler iptal edilebilir!" });

            request.Status = RequestStatus.IptalEdildi;
            request.Updated = DateTime.Now;
            await _requestRepository.UpdateAsync(request);
            await _adminNotifier.PushStatsAsync("Bir talep üye tarafından iptal edildi.");
            return Json(new ResultModel { Status = true, Message = "Talebiniz iptal edildi.", Data = new { statusText = RequestStatus.IptalEdildi.GetDisplayName() } });
        }
    }
}
