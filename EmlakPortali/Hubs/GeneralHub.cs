using EmlakPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EmlakPortali.Hubs
{
    // SignalR hub'ı (hocanın GeneralHub sınıfı). Yalnızca oturum açmış kullanıcılar bağlanabilir.
    // Yöneticiler "Admins", editörler "Editors" grubuna eklenir. Sunucu bütün bildirimleri yöneticilere,
    // yalnızca ilan ve yorum bildirimlerini editörlere gönderir.
    // Üyelere talep durumu değişikliği Clients.User(userId) ile kişisel olarak iletilir.
    [Authorize]
    public class GeneralHub : Hub
    {
        public const string AdminGroup = "Admins";
        public const string EditorGroup = "Editors";

        public override async Task OnConnectedAsync()
        {
            if (Context.User?.IsInRole(AppRoles.Admin) == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, AdminGroup);
            }
            else if (Context.User?.IsInRole(AppRoles.Editor) == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, EditorGroup);
            }
            await base.OnConnectedAsync();
        }
    }
}
