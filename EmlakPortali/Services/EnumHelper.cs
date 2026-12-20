using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EmlakPortali.Services
{
    // Enum değerlerinin [Display(Name="...")] Türkçe adlarını döndürür.
    public static class EnumHelper
    {
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
        }

        public static string ToSlug(string text)
        {
            var map = new Dictionary<char, string> { ['ç'] = "c", ['ğ'] = "g", ['ı'] = "i", ['İ'] = "i", ['ö'] = "o", ['ş'] = "s", ['ü'] = "u",
                ['Ç'] = "c", ['Ğ'] = "g", ['Ö'] = "o", ['Ş'] = "s", ['Ü'] = "u" };
            var sb = new System.Text.StringBuilder();
            foreach (var ch in text.Trim())
            {
                if (map.TryGetValue(ch, out var r)) sb.Append(r);
                else if (char.IsLetterOrDigit(ch)) sb.Append(char.ToLowerInvariant(ch));
                else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
            }
            return sb.ToString().Trim('-');
        }

        public static string Price(decimal price, Models.ListingType type)
            => price.ToString("N0", new System.Globalization.CultureInfo("tr-TR")) + " TL" + (type == Models.ListingType.Kiralik ? " / ay" : "");
    }
}
