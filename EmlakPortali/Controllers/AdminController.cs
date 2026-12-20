using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Yönetici paneli ana sayfası ve bildirimler.
    // [Authorize(Roles = AppRoles.Panel)]: Admin ve Editör girebilir; Uye rolündeki kullanıcı URL'yi doğrudan yazsa bile AccessDenied sayfasına yönlenir.
    [Authorize(Roles = AppRoles.Panel)]
    public class AdminController : Controller
    {
        private readonly DashboardService _dashboard;
        private readonly ListingRequestRepository _requestRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        public AdminController(DashboardService dashboard, ListingRequestRepository requestRepository, NotificationRepository notificationRepository, IMapper mapper)
        {
            _dashboard = dashboard;
            _requestRepository = requestRepository;
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }

        // Editör (Admin olmayan panel kullanıcısı) ise yalnızca ilan ve yorum bildirimleri gösterilir.
        private bool IsEditorOnly => !User.IsInRole(AppRoles.Admin);

        public async Task<IActionResult> Index()
        {
            var model = await _dashboard.GetStatsAsync(IsEditorOnly);
            if (!IsEditorOnly)
            {
                var requests = await _requestRepository.GetAllWithDetailsAsync(null);
                model.LatestRequests = _mapper.Map<List<RequestModel>>(requests.Take(6).ToList());
            }
            model.LatestNotifications = _mapper.Map<List<NotificationModel>>(await _notificationRepository.GetLatestAsync(6, IsEditorOnly));
            return View(model);
        }

        // Güncel istatistikler (jQuery AJAX; kenar menü rozetleri ve sayaçlar için)
        [HttpGet]
        public async Task<IActionResult> Stats()
        {
            var stats = await _dashboard.GetStatsAsync(IsEditorOnly);
            return Json(stats);
        }

        // Üst menüdeki bildirim zili için (jQuery AJAX)
        [HttpGet]
        public async Task<IActionResult> LatestNotifications()
        {
            var list = _mapper.Map<List<NotificationModel>>(await _notificationRepository.GetLatestAsync(5, IsEditorOnly));
            var unread = await _notificationRepository.CountUnreadAsync(IsEditorOnly);
            return Json(new { unread, items = list });
        }

        public async Task<IActionResult> Notifications()
        {
            var list = _mapper.Map<List<NotificationModel>>(await _notificationRepository.GetLatestAsync(100, IsEditorOnly));
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllRead()
        {
            await _notificationRepository.MarkAllReadAsync(IsEditorOnly);
            return Json(new ResultModel { Status = true, Message = "Tüm bildirimler okundu olarak işaretlendi." });
        }
    }
}
