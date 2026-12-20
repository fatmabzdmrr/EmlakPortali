using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace EmlakPortali.Localisation
{
    // Doğrulama mesajlarının Türkçeleştirilmesi (hocanın ErrorDescription sınıfıyla aynı klasörde).
    //
    // 1) int, bool, enum gibi boş bırakılamayan alanlara ASP.NET Core kendiliğinden bir [Required] ekler ve
    //    tarayıcıya İngilizce "The X field is required." mesajı yazar. Bu sınıf, ErrorMessage'ı olmayan
    //    alanlara Türkçe mesajlı [Required] ekleyerek bu İngilizce mesajın oluşmasını önler.
    // 2) Mesajı yazılmamış diğer doğrulama özniteliklerine (ör. [StringLength]) Türkçe varsayılan mesaj verir.
    public class TurkishValidationMetadataProvider : IValidationMetadataProvider
    {
        public void CreateValidationMetadata(ValidationMetadataProviderContext context)
        {
            var type = context.Key.ModelType;
            var validators = context.ValidationMetadata.ValidatorMetadata;

            if (type.IsValueType && Nullable.GetUnderlyingType(type) == null && !validators.OfType<RequiredAttribute>().Any())
            {
                validators.Add(new RequiredAttribute { ErrorMessage = "{0} alanı zorunludur!" });
            }

            foreach (var attribute in validators.OfType<ValidationAttribute>())
            {
                if (!string.IsNullOrEmpty(attribute.ErrorMessage) || attribute.ErrorMessageResourceType != null) continue;
                attribute.ErrorMessage = attribute switch
                {
                    RequiredAttribute => "{0} alanı zorunludur!",
                    StringLengthAttribute => "{0} en fazla {1} karakter olmalıdır!",
                    RangeAttribute => "{0} {1} ile {2} arasında olmalıdır!",
                    EmailAddressAttribute => "Geçerli bir e-posta adresi giriniz!",
                    CompareAttribute => "{0} ile {1} eşleşmiyor!",
                    RegularExpressionAttribute => "{0} geçerli biçimde değil!",
                    _ => attribute.ErrorMessage
                };
            }
        }

        // Model bağlama (form değerini C# türüne çevirme) hatalarının Türkçe karşılıkları.
        public static void SetTurkishBindingMessages(MvcOptions options)
        {
            var m = options.ModelBindingMessageProvider;
            m.SetValueIsInvalidAccessor(x => $"'{x}' değeri geçersizdir!");
            m.SetAttemptedValueIsInvalidAccessor((x, f) => $"'{x}' değeri {f} alanı için geçersizdir!");
            m.SetNonPropertyAttemptedValueIsInvalidAccessor(x => $"'{x}' değeri geçersizdir!");
            m.SetUnknownValueIsInvalidAccessor(f => $"{f} alanına girilen değer geçersizdir!");
            m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Girilen değer geçersizdir!");
            m.SetValueMustBeANumberAccessor(f => $"{f} alanına sayı giriniz!");
            m.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alana sayı giriniz!");
            m.SetValueMustNotBeNullAccessor(x => $"{x} alanı boş bırakılamaz!");
            m.SetMissingBindRequiredValueAccessor(f => $"{f} alanı için değer girilmedi!");
            m.SetMissingKeyOrValueAccessor(() => "Değer girilmedi!");
            m.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi boş olamaz!");
        }
    }
}
