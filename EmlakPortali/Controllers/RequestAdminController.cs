using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Satın alma / kiralama taleplerinin yönetimi (yönetici).
    // Yalnızca Admin (Editör bu sayfalara erişemez).
    [Authorize(Roles = AppRoles.Admin)]
    public class RequestAdminController : Controller
    {
        private readonly ListingRequestRepository _requestRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly AdminNotificationService _adminNotifier;

        public RequestAdminController(ListingRequestRepository requestRepository, ListingRepository listingRepository, IMapper mapper,
            INotyfService notify, AdminNotificationService adminNotifier)
        {
            _requestRepository = requestRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
            _notify = notify;
            _adminNotifier = adminNotifier;
        }

        public async Task<IActionResult> Index(RequestStatus? status)
        {
            var list = await _requestRepository.GetAllWithDetailsAsync(status);
            ViewBag.Status = status;
            return View(_mapper.Map<List<RequestModel>>(list));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var request = await _requestRepository.GetDetailAsync(id);
            if (request == null) return NotFound();
            return View(_mapper.Map<RequestModel>(request));
        }

        // Talebi onaylama / reddetme. İlan durumu isteğe bağlı olarak ayrıca güncellenir;
        // talebin onaylanması kendiliğinden ilanı "Satıldı" yapmaz.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(RequestStatusModel model)
        {
            var request = await _requestRepository.GetDetailAsync(model.Id);
            if (request == null) return NotFound();
            if (!ModelState.IsValid || model.Status == RequestStatus.IptalEdildi)
            {
                _notify.Error("Geçerli bir durum seçiniz!");
                return RedirectToAction(nameof(Detail), new { id = model.Id });
            }
            if (request.Status == RequestStatus.IptalEdildi)
            {
                _notify.Error("Üye tarafından iptal edilen talep güncellenemez!");
                return RedirectToAction(nameof(Detail), new { id = model.Id });
            }

            request.Status = model.Status;
            request.AdminNote = string.IsNullOrWhiteSpace(model.AdminNote) ? null : model.AdminNote.Trim();
            request.RespondedAt = model.Status == RequestStatus.Beklemede ? null : DateTime.Now;
            request.Updated = DateTime.Now;
            await _requestRepository.UpdateAsync(request);

            var info = $"Talep #{request.Id}: {request.Status.GetDisplayName()}";
            if (model.NewListingStatus.HasValue && Enum.IsDefined(typeof(ListingStatus), model.NewListingStatus.Value))
            {
                var listing = request.Listing;
                listing.Status = model.NewListingStatus.Value;
                listing.IsActive = listing.Status == ListingStatus.Aktif;
                listing.Updated = DateTime.Now;
                await _listingRepository.UpdateAsync(listing);
                info += $" — {listing.ListingNo}: {listing.Status.GetDisplayName()}";
            }

            // Üyenin "Taleplerim" sayfası açıksa durum anlık değişir (SignalR, kişisel mesaj).
            await _adminNotifier.NotifyUserRequestAsync(request.AppUserId, request.Id, request.Status, request.Status.GetDisplayName(), request.AdminNote, request.Listing.Title);
            await _adminNotifier.PushStatsAsync(info);

            _notify.Success("Talep durumu güncellendi.");
            return RedirectToAction(nameof(Detail), new { id = model.Id });
        }
    }
}
