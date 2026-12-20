// Taleplerim sayfası: iptal (jQuery AJAX), durum yenileme (jQuery AJAX) ve SignalR ile anlık durum güncellemesi.
$(function () {
    function setStatus(id, status, text, note) {
        var $row = $('tr[data-request-id="' + id + '"]');
        $row.find(".js-status").attr("class", "ep-status ep-status-" + status + " js-status").text(text);
        if (note !== undefined) $row.find(".js-note").text(note || "-");
        if (status !== 1) $row.find(".js-cancel").remove();
    }

    $(document).on("click", ".js-cancel", function () {
        if (!confirm("Bu talebi iptal etmek istediğinize emin misiniz?")) return;
        var id = $(this).data("id");
        $.ajax({
            url: "/Request/Cancel", method: "POST", data: { id: id },
            success: function (r) {
                if (!r.status) { epToast("error", r.message); return; }
                setStatus(id, 4, r.data.statusText);
                epToast("success", r.message);
            },
            error: function () { epToast("error", "İşlem sırasında bir hata oluştu."); }
        });
    });

    $("#refreshStatuses").on("click", function () {
        $.ajax({
            url: "/Request/MyStatuses", method: "GET",
            success: function (list) {
                $.each(list, function (i, r) { setStatus(r.id, r.status, r.statusText, r.adminNote); });
                epToast("success", "Talep durumları güncellendi.");
            }
        });
    });

    // SignalR: yönetici talebin durumunu değiştirdiğinde bu kullanıcıya kişisel mesaj gelir.
    if (window.signalR) {
        var conn = new signalR.HubConnectionBuilder().withUrl("/general-hub").withAutomaticReconnect().build();
        conn.on("onRequestStatusChanged", function (d) {
            setStatus(d.id, d.status, d.statusText, d.adminNote);
            epToast("success", "Talebinizin durumu güncellendi: " + d.listingTitle + " → " + d.statusText);
        });
        conn.start().catch(function (err) { console.log("SignalR bağlantı hatası", err); });
    }
});
