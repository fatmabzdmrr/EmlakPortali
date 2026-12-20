// =========================================================
// Yönetici paneli ortak betikleri: jQuery AJAX + SignalR (GeneralHub)
// =========================================================

// AJAX POST isteklerine antiforgery belirteci
$.ajaxSetup({
    beforeSend: function (xhr, settings) {
        if (settings.type && settings.type.toUpperCase() !== "GET") {
            xhr.setRequestHeader("RequestVerificationToken", $('#afForm input[name="__RequestVerificationToken"]').val());
        }
    }
});

window.epToast = function (type, message) {
    // Notyf, layout içinde "const notyf" olarak tanımlanır (window.notyf olmaz)
    if (typeof notyf !== "undefined") { type === "error" ? notyf.error(message) : notyf.success(message); return; }
    alert(message);
};
window.epEscape = function (s) { return $("<div>").text(s == null ? "" : s).html(); };

// ---------- İstatistikleri sayfadaki tüm ilgili alanlara yaz ----------
// Sayfada class="js-stat-activeListings" gibi elemanlar varsa sunucudan gelen değerle güncellenir.
function applyStats(stats) {
    if (!stats) return;
    $.each(stats, function (key, value) {
        if (typeof value !== "number") return;
        var $el = $(".js-stat-" + key);
        if (!$el.length) return;
        // Kenar menüdeki rozetler 0 ise gizlenir
        $el.each(function () {
            var $e = $(this);
            var text = ($e.hasClass("badge") && value === 0) ? "" : value;
            if ($e.text() != String(text)) { $e.text(text); $e.closest(".card").addClass("ep-highlight"); setTimeout(function () { $e.closest(".card").removeClass("ep-highlight"); }, 1500); }
        });
    });
    setNotifCount(stats.unreadNotifications);
    $(document).trigger("ep:stats", [stats]);
}

function setNotifCount(n) {
    $("#notifCount").text(n > 0 ? (n > 9 ? "9+" : n) : "");
}

function notifItem(n) {
    return '<a class="dropdown-item d-flex align-items-center" href="' + epEscape(n.url || "#") + '">' +
        '<div class="mr-3"><div class="icon-circle bg-' + epEscape(n.color) + '"><i class="fas ' + epEscape(n.icon) + ' text-white"></i></div></div>' +
        '<div><div class="small text-gray-500">' + epEscape(n.createdText) + '</div>' +
        '<span class="' + (n.isRead ? "" : "font-weight-bold") + '">' + epEscape(n.title) + '</span><div class="small">' + epEscape(n.message) + '</div></div></a>';
}

// ---------- Bildirim zili: son bildirimler (jQuery AJAX) ----------
function loadNotifications() {
    $.ajax({
        url: "/Admin/LatestNotifications", method: "GET",
        success: function (r) {
            setNotifCount(r.unread);
            var html = r.items.length ? $.map(r.items, notifItem).join("") : '<span class="dropdown-item small text-gray-500">Bildirim yok.</span>';
            $("#notifList").html(html);
        }
    });
}

$(function () {
    loadNotifications();
    $.ajax({ url: "/Admin/Stats", method: "GET", success: applyStats });

    $("#markAllRead").on("click", function (e) {
        e.preventDefault();
        $.ajax({
            url: "/Admin/MarkAllRead", method: "POST",
            success: function (r) { epToast("success", r.message); loadNotifications(); $(".js-notif-row").removeClass("font-weight-bold"); }
        });
    });

    // ---------- SignalR bağlantısı ----------
    if (!window.signalR) return;
    var hub = new signalR.HubConnectionBuilder()
        .withUrl("/general-hub")
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Warning)
        .build();

    function live(on, text) {
        $("#liveDot").toggleClass("on", on);
        $("#liveText").text(text);
    }

    // Yeni talep / yorum / üye: bildirim + istatistik
    hub.on("onNotification", function (n, stats) {
        applyStats(stats);
        loadNotifications();
        epToast("success", n.title + ": " + n.message);
        $("#liveInfo").stop(true, true).show().html('<i class="fas fa-bell mr-1"></i><strong>' + epEscape(n.title) + '</strong> — ' + epEscape(n.message)).delay(6000).fadeOut(800);
        $(document).trigger("ep:notification", [n]);
    });

    // İlan, kategori, talep veya yorum durumu değişti: yalnızca istatistik
    hub.on("onStatsChanged", function (stats, info) {
        applyStats(stats);
        if (info) $("#liveInfo").stop(true, true).show().html('<i class="fas fa-sync-alt mr-1"></i>' + epEscape(info)).delay(5000).fadeOut(800);
    });

    hub.onreconnecting(function () { live(false, "Bağlantı yeniden kuruluyor…"); });
    hub.onreconnected(function () { live(true, "Canlı bağlantı aktif"); });
    hub.onclose(function () { live(false, "Canlı bağlantı kapalı"); });

    hub.start()
        .then(function () { live(true, "Canlı bağlantı aktif"); })
        .catch(function (err) { live(false, "Canlı bağlantı kurulamadı"); console.log(err); });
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
