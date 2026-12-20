using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.Models
{
    // Kategorinin hangi tür mülk olduğunu belirtir; ilan formunda ve detay sayfasında
    // hangi alanların gösterileceğine bu değer karar verir (ör. arsada oda sayısı yoktur).
    public enum PropertyKind
    {
        [Display(Name = "Konut")] Konut = 1,
        [Display(Name = "İş Yeri")] IsYeri = 2,
        [Display(Name = "Arsa")] Arsa = 3
    }

    public enum ListingType
    {
        [Display(Name = "Satılık")] Satilik = 1,
        [Display(Name = "Kiralık")] Kiralik = 2
    }

    public enum ListingStatus
    {
        [Display(Name = "Aktif")] Aktif = 1,
        [Display(Name = "Pasif")] Pasif = 2,
        [Display(Name = "Satıldı")] Satildi = 3,
        [Display(Name = "Kiralandı")] Kiralandi = 4
    }

    public enum RequestType
    {
        [Display(Name = "Satın Alma")] SatinAlma = 1,
        [Display(Name = "Kiralama")] Kiralama = 2
    }

    public enum RequestStatus
    {
        [Display(Name = "Beklemede")] Beklemede = 1,
        [Display(Name = "Onaylandı")] Onaylandi = 2,
        [Display(Name = "Reddedildi")] Reddedildi = 3,
        [Display(Name = "İptal Edildi")] IptalEdildi = 4
    }

    public enum CommentStatus
    {
        [Display(Name = "Onay Bekliyor")] Beklemede = 1,
        [Display(Name = "Onaylandı")] Onaylandi = 2,
        [Display(Name = "Reddedildi")] Reddedildi = 3
    }
}
