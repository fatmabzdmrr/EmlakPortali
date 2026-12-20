// İlan listesi: gelişmiş filtreleme, sıralama ve sayfalama jQuery AJAX ile yapılır.
// Sunucu (ListingController) X-Requested-With başlığını görünce yalnızca _ListingResults partial'ını döndürür.
$(function () {
    var $form = $("#filterForm"), $results = $("#listingResults");

    function serialize() {
        // Boş alanlar adrese eklenmez
        return $form.find("input, select").filter(function () {
            if (this.type === "checkbox") return this.checked;
            return $(this).val() !== "" && !(this.name === "Page" && $(this).val() === "1");
        }).serialize();
    }

    function load(pushState) {
        var query = serialize();
        $results.addClass("ep-loading");
        $.ajax({
            url: $form.attr("action"),
            method: "GET",
            data: query,
            headers: { "X-Requested-With": "XMLHttpRequest" },
            success: function (html) {
                $results.html(html);
                if (pushState) history.pushState(null, "", $form.attr("action") + (query ? "?" + query : ""));
            },
            error: function () { epToast("error", "İlanlar yüklenirken bir hata oluştu."); },
            complete: function () { $results.removeClass("ep-loading"); }
        });
    }

    $form.on("submit", function (e) {
        e.preventDefault();
        $("#pageHidden").val(1);
        load(true);
        if (window.innerWidth < 992) $("html, body").animate({ scrollTop: $results.offset().top - 10 }, 200);
    });

    // Seçim kutuları ve onay kutuları değişince otomatik filtrele
    $form.on("change", "select, input[type=checkbox]", function () { $form.trigger("submit"); });

    $results.on("change", "#sortSelect", function () {
        $("#sortHidden").val($(this).val());
        $("#pageHidden").val(1);
        load(true);
    });

    $results.on("click", ".js-page", function (e) {
        e.preventDefault();
        if ($(this).parent().hasClass("disabled") || $(this).parent().hasClass("active")) return;
        $("#pageHidden").val($(this).data("page"));
        load(true);
        $("html, body").animate({ scrollTop: $results.offset().top - 80 }, 200);
    });

    // Tarayıcının geri / ileri düğmeleri
    window.addEventListener("popstate", function () { location.reload(); });
});
