// İlan detay sayfası: fotoğraf galerisi, favori, talep ve yorum (jQuery AJAX)
$(function () {
    // ---------- Galeri ----------
    var $thumbs = $(".js-thumb"), current = 0;
    function show(i) {
        if ($thumbs.length === 0) return;
        current = (i + $thumbs.length) % $thumbs.length;
        var $t = $thumbs.eq(current);
        $("#galleryMain").attr("src", $t.data("src")).attr("alt", $t.data("caption") || "");
        $("#lightboxImg").attr("src", $t.data("src"));
        $("#galleryCaption").text($t.data("caption") || "");
        $("#galleryIndex").text(current + 1);
        $("#galleryCredit").text($t.data("credit") || "");
        $thumbs.removeClass("active");
        $t.addClass("active");
        var strip = $t.parent()[0], el = $t[0];
        if (strip) strip.scrollTo({ left: el.offsetLeft - strip.clientWidth / 2 + el.clientWidth / 2, behavior: "smooth" });
    }
    $thumbs.on("click", function () { show(parseInt($(this).data("index"), 10)); });
    $(document).on("click", ".js-gal-prev", function () { show(current - 1); });
    $(document).on("click", ".js-gal-next", function () { show(current + 1); });
    $(document).on("keydown", function (e) {
        if ($thumbs.length < 2 || $(e.target).is("input, textarea, select")) return;
        if (e.key === "ArrowLeft") show(current - 1);
        if (e.key === "ArrowRight") show(current + 1);
    });

    // ---------- Detaydaki favori düğmesi ----------
    $(".js-fav-detail").on("click", function () {
        var $b = $(this), id = $b.data("id");
        toggleFavorite(id, function (isFav) {
            $b.toggleClass("btn-gold", isFav).toggleClass("btn-outline-ep", !isFav);
            $b.find("i").attr("class", (isFav ? "fas" : "far") + " fa-heart me-1");
            $b.find("span").text(isFav ? "Favorilerimde" : "Favorilere Ekle");
        });
    });

    // ---------- Satın alma / kiralama talebi ----------
    $("#requestForm").on("submit", function (e) {
        e.preventDefault();
        var $f = $(this), $btn = $f.find("button[type=submit]");
        // Telefon isteğe bağlıdır (demo sitede gerçek numara istenmez); mesaj zorunludur.
        var msg = $.trim($f.find("[name=Message]").val());
        if (msg.length < 10) {
            epToast("error", "Mesaj en az 10 karakter olmalıdır!");
            return;
        }
        $btn.prop("disabled", true);
        $.ajax({
            url: $f.attr("action"), method: "POST", data: $f.serialize(),
            success: function (r) {
                if (!r.status) { epToast("error", r.message); $btn.prop("disabled", false); return; }
                epToast("success", r.message);
                $("#requestBox").find("form").replaceWith(
                    '<p class="ep-note mb-2">' + epEscape(r.message) + '</p><a class="btn btn-outline-ep w-100" href="/Request/Index">Taleplerimi Görüntüle</a>');
            },
            error: function () { epToast("error", "Talep gönderilirken bir hata oluştu."); $btn.prop("disabled", false); }
        });
    });

    // ---------- Yorum ----------
    $("#commentForm").on("submit", function (e) {
        e.preventDefault();
        var $f = $(this), $btn = $f.find("button[type=submit]");
        if ($.trim($f.find("[name=Content]").val()).length < 5) { epToast("error", "Yorum en az 5 karakter olmalıdır!"); return; }
        $btn.prop("disabled", true);
        $.ajax({
            url: $f.attr("action"), method: "POST", data: $f.serialize(),
            success: function (r) {
                $btn.prop("disabled", false);
                if (!r.status) { epToast("error", r.message); return; }
                epToast("success", r.message);
                $("#noComment").remove();
                var d = r.data;
                $("#commentList").prepend(
                    '<div class="ep-comment d-flex gap-3"><span class="ep-avatar">' + epEscape((d.fullName || "?").substring(0, 1)) + '</span>' +
                    '<div class="flex-grow-1"><div class="d-flex justify-content-between flex-wrap gap-2"><strong>' + epEscape(d.fullName) + '</strong>' +
                    '<span class="ep-status ep-status-1">Onay Bekliyor</span></div>' +
                    '<div class="small text-muted mb-1">' + epEscape(d.date) + ' · yalnızca siz görüyorsunuz</div><div>' + epEscape(d.content) + '</div></div></div>');
                $f[0].reset();
            },
            error: function () { $btn.prop("disabled", false); epToast("error", "Yorum gönderilirken bir hata oluştu."); }
        });
    });
});
