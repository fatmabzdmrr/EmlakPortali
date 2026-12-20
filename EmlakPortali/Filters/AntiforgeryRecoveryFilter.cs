using AspNetCoreHero.ToastNotification.Abstractions;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace EmlakPortali.Filters
{
    // Antiforgery (CSRF) doğrulaması başarısız olduğunda çıplak "HTTP 400" sayfası yerine anlaşılır bir yanıt verir.
    //
    // Tipik durum: Form açıkken başka bir sekmede oturum açılır veya kapatılır. Sayfadaki belirteç eski oturuma
    // ait kaldığı için [ValidateAntiForgeryToken] isteği reddeder. Güvenlik denetimi KALDIRILMAZ:
    // istek yine işlenmez (veri kaydedilmez); yalnızca kullanıcıya ne olduğu söylenir ve form yeni belirteçle yenilenir.
    //   - Normal form gönderimi: kullanıcı aynı sayfaya (GET) geri gönderilir ve uyarı gösterilir.
    //   - AJAX isteği: ResultModel { Status = false } döner; sayfa kısa süre sonra yenilenerek belirteç tazelenir.
    public class AntiforgeryRecoveryFilter : IAlwaysRunResultFilter
    {
        public const string Message = "Oturum bilginiz değiştiği için (ör. başka bir sekmede giriş veya çıkış yapıldı) güvenlik doğrulaması yenilendi. İşleminiz kaydedilmedi; lütfen tekrar deneyiniz.";

        private readonly INotyfService _notyf;
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public AntiforgeryRecoveryFilter(INotyfService notyf, ITempDataDictionaryFactory tempDataFactory)
        {
            _notyf = notyf;
            _tempDataFactory = tempDataFactory;
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is not IAntiforgeryValidationFailedResult) return;

            var request = context.HttpContext.Request;
            if (request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                context.Result = new JsonResult(new ResultModel { Status = false, Message = Message, Data = new { reload = true } });
                return;
            }

            _notyf.Warning(Message);
            // İstek eylem çalışmadan reddedildiği için TempData kendiliğinden kaydedilmez; uyarı yönlendirmeden sonra görünsün diye kaydedilir.
            _tempDataFactory.GetTempData(context.HttpContext).Save();

            // Formun bulunduğu sayfaya dönülür (yalnızca site içi adres). Bilinmiyorsa aynı adresin GET sürümü açılır.
            var urlHelper = (context.Controller as Controller)?.Url;
            var referer = request.Headers.Referer.ToString();
            string target = request.PathBase + request.Path;
            if (Uri.TryCreate(referer, UriKind.Absolute, out var uri) && uri.Host == request.Host.Host && (uri.Port == (request.Host.Port ?? uri.Port)))
            {
                var local = uri.PathAndQuery;
                if (urlHelper == null || urlHelper.IsLocalUrl(local)) target = local;
            }
            context.Result = new RedirectResult(target);
        }

        public void OnResultExecuted(ResultExecutedContext context) { }
    }
}
