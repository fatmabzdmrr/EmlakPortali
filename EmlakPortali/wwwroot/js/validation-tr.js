// jQuery Validate eklentisinin varsayılan (İngilizce) mesajlarını Türkçe yapar.
// Data Annotation mesajları zaten Türkçedir; bu dosya yalnızca tarayıcıdaki
// genel kurallar (sayı, en az, en çok vb.) için kullanılır.
(function ($) {
    if (!$ || !$.validator) return;
    $.extend($.validator.messages, {
        required: "Bu alan zorunludur!",
        email: "Geçerli bir e-posta adresi giriniz!",
        url: "Geçerli bir web adresi giriniz!",
        date: "Geçerli bir tarih giriniz!",
        number: "Geçerli bir sayı giriniz!",
        digits: "Yalnızca rakam giriniz!",
        equalTo: "Değerler eşleşmiyor!",
        maxlength: $.validator.format("En fazla {0} karakter giriniz!"),
        minlength: $.validator.format("En az {0} karakter giriniz!"),
        rangelength: $.validator.format("{0} ile {1} karakter arasında giriniz!"),
        range: $.validator.format("{0} ile {1} arasında bir değer giriniz!"),
        max: $.validator.format("{0} veya daha küçük bir değer giriniz!"),
        min: $.validator.format("{0} veya daha büyük bir değer giriniz!"),
        step: $.validator.format("{0} değerinin katı olan bir sayı giriniz!")
    });
})(window.jQuery);
