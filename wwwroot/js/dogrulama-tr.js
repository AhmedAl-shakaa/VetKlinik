// jQuery Validation يتوقع الصيغة الإنجليزية (120.50).
// نجعله يقبل الصيغة التركية: 120,50 و1.250,50
(function ($) {
    function trSayiyaCevir(deger) {
        return parseFloat(deger.replace(/\./g, "").replace(",", "."));
    }

    // number: أرقام، ونقطة للآلاف (كل 3 أرقام)، وفاصلة للعشري
    $.validator.methods.number = function (value, element) {
        return this.optional(element) ||
            /^-?(?:\d+|\d{1,3}(?:\.\d{3})+)(?:,\d+)?$/.test(value);
    };

    // range: يحوّل القيمة التركية لرقم قبل المقارنة
    $.validator.methods.range = function (value, element, param) {
        var sayi = trSayiyaCevir(value);
        return this.optional(element) || (sayi >= param[0] && sayi <= param[1]);
    };
})(jQuery);