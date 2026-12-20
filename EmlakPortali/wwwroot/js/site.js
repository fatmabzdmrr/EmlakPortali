// =========================================================
// Emlak Portalı – ortak kullanıcı arayüzü betikleri (jQuery)
// =========================================================

// Her jQuery AJAX POST isteğine antiforgery belirteci eklenir (Program.cs: HeaderName = "RequestVerificationToken").
$.ajaxSetup({
    beforeSend: function (xhr, settings) {
        if (settings.type && settings.type.toUpperCase() !== "GET") {
            xhr.setRequestHeader("RequestVerificationToken", $('#afForm input[name="__RequestVerificationToken"]').val());
        }
    }
});

// Bildirim (Notyf varsa onu, yoksa basit bir Bootstrap uyarısı kullanır)
window.epToast = function (type, message) {
    if (typeof notyf !== "undefined") { // Notyf, layout içinde "const notyf" olarak tanımlanır
        type === "error" ? notyf.error(message) : notyf.success(message);
        return;
    }
    var cls = type === "error" ? "danger" : "success";
    var $t = $('<div class="alert alert-' + cls + ' shadow position-fixed bottom-0 end-0 m-3" style="z-index:2000;max-width:360px"></div>').html(message);
    $("body").append($t);
    setTimeout(function () { $t.fadeOut(400, function () { $t.remove(); }); }, 4000);
};

// HTML'e güvenli metin yazmak için
window.epEscape = function (s) { return $("<div>").text(s == null ? "" : s).html(); };

// ---------- Favori ekle / çıkar (sayfa yenilenmeden) ----------
function toggleFavorite(listingId, onDone) {
    $.ajax({
        url: "/Favorite/Toggle",
        method: "POST",
        data: { listingId: listingId },
        success: function (r) {
            if (!r.status) { epToast("error", r.message); return; }
            epToast("success", r.message);
            onDone(r.data.isFavorite);
        },
        error: function (xhr) {
            // Oturum açılmamışsa giriş sayfasına yönlendir
            if (xhr.status === 401 || xhr.status === 0 || (xhr.responseText || "").indexOf("Oturum Aç") > -1) {
                window.location = "/Account/Login?returnUrl=" + encodeURIComponent(location.pathname + location.search);
            } else {
                epToast("error", "İşlem sırasında bir hata oluştu.");
            }
        }
    });
}

$(document).on("click", ".js-fav", function (e) {
    e.preventDefault();
    var $btn = $(this), id = $btn.data("id");
    toggleFavorite(id, function (isFav) {
        $('.js-fav[data-id="' + id + '"]').toggleClass("active", isFav)
            .attr("title", isFav ? "Favorilerden çıkar" : "Favorilere ekle")
            .find("i").attr("class", (isFav ? "fas" : "far") + " fa-heart");
        // Favorilerim sayfasında çıkarılan kart listeden kaldırılır
        var $list = $("#favList");
        if (!isFav && $list.data("remove-on-unfav")) {
            $list.find('.js-fav-col[data-id="' + id + '"]').fadeOut(250, function () {
                $(this).remove();
                if ($list.children().length === 0) $("#favEmpty").removeClass("d-none");
            });
        }
    });
});

// ---------- Güvenlik doğrulaması yenilendiğinde (AJAX) ----------
// Sunucu, antiforgery belirteci eski oturuma ait kaldığında { status:false, data:{ reload:true } } döner
// (Filters/AntiforgeryRecoveryFilter.cs). Mesaj ilgili işlemde gösterilir; sayfa yenilenerek belirteç tazelenir.
$(document).ajaxSuccess(function (e, xhr, settings, r) {
    if (r && r.status === false && r.data && r.data.reload) {
        setTimeout(function () { location.reload(); }, 2500);
    }
});

// ---------- Art arda form gönderimini önleme ----------
// Normal (AJAX olmayan) POST formlarında gönder düğmesi, form gerçekten gönderildiğinde kısa süreliğine kilitlenir.
// Doğrulama hatası, onay penceresinde "İptal" veya AJAX ile gönderilen formlar etkilenmez (varsayılan davranış engellenmişse).
$(document).on("submit", "form", function (e) {
    var form = this;
    if ((form.getAttribute("method") || "get").toLowerCase() !== "post") return;
    setTimeout(function () {
        if (e.isDefaultPrevented() || (e.originalEvent && e.originalEvent.defaultPrevented)) return;
        var $btns = $(form).find("button[type=submit], input[type=submit], button:not([type])");
        $btns.prop("disabled", true);
        setTimeout(function () { $btns.prop("disabled", false); }, 8000); // dosya indirme gibi sayfa değişmeyen durumlar için
    }, 0);
});
// Tarayıcıda "Geri" ile dönüldüğünde düğmeler yeniden etkin olur
window.addEventListener("pageshow", function (ev) { if (ev.persisted) $("form button[type=submit], form input[type=submit], form button:not([type])").prop("disabled", false); });
