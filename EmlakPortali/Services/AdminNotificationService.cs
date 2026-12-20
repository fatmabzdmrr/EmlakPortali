using AutoMapper;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Services
{
    // Bildirimi veri tabanına kaydeder ve SignalR ile yönetici paneline anlık olarak iletir.
    public class AdminNotificationService
    {
        private readonly NotificationRepository _notifications;
        private readonly DashboardService _dashboard;
        private readonly IHubContext<GeneralHub> _hub;
        private readonly IMapper _mapper;

        public AdminNotificationService(NotificationRepository notifications, DashboardService dashboard, IHubContext<GeneralHub> hub, IMapper mapper)
        {
            _notifications = notifications;
            _dashboard = dashboard;
            _hub = hub;
            _mapper = mapper;
        }

        // Yeni bildirim + güncel istatistikler "onNotification" olayıyla yönetim paneline gönderilir.
        public async Task NotifyAsync(string title, string message, string? url, string icon, string color)
        {
            var n = new Notification { Title = title, Message = message, Url = url, Icon = icon, Color = color };
            await _notifications.AddAsync(n);
            var model = _mapper.Map<NotificationModel>(n);
            await _hub.Clients.Group(GeneralHub.AdminGroup).SendAsync("onNotification", model, await _dashboard.GetStatsAsync());

            // Editör yalnızca ilan ve yorum bildirimlerini alır; diğerlerinde yalnızca sayaçları güncellenir.
            var editorStats = await _dashboard.GetStatsAsync(editorView: true);
            if (NotificationRepository.IsEditorVisible(url))
                await _hub.Clients.Group(GeneralHub.EditorGroup).SendAsync("onNotification", model, editorStats);
            else
                await _hub.Clients.Group(GeneralHub.EditorGroup).SendAsync("onStatsChanged", editorStats, null);
        }

        // Bildirim oluşturmadan yalnızca istatistikleri yeniler (ilan ekleme/silme, durum değişikliği vb.).
        public async Task PushStatsAsync(string? info = null)
        {
            await _hub.Clients.Group(GeneralHub.AdminGroup).SendAsync("onStatsChanged", await _dashboard.GetStatsAsync(), info);
            await _hub.Clients.Group(GeneralHub.EditorGroup).SendAsync("onStatsChanged", await _dashboard.GetStatsAsync(editorView: true), info);
        }

        // Talep durumu değişince talebin sahibine kişisel bildirim gönderilir.
        public async Task NotifyUserRequestAsync(string userId, int requestId, RequestStatus status, string statusText, string? adminNote, string listingTitle)
        {
            await _hub.Clients.User(userId).SendAsync("onRequestStatusChanged", new
            {
                id = requestId,
                status = (int)status,
                statusText,
                adminNote,
                listingTitle
            });
        }
    }
}
