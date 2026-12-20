using System.ComponentModel.DataAnnotations;
using EmlakPortali.Models;

namespace EmlakPortali.ViewModels
{
    // İlan ViewModel'i: yönetici formunda (ekle/düzenle) ve ilan kartlarında kullanılır.
    public class ListingModel : BaseModel
    {
        [Display(Name = "İlan No")]
        public string? ListingNo { get; set; }

        [Display(Name = "İlan Başlığı")]
        [Required(ErrorMessage = "İlan başlığı giriniz!")]
        [StringLength(150, MinimumLength = 10, ErrorMessage = "İlan başlığı 10-150 karakter olmalıdır!")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "İlan açıklaması giriniz!")]
        [MinLength(30, ErrorMessage = "Açıklama en az 30 karakter olmalıdır!")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Fiyat (TL)")]
        [Required(ErrorMessage = "Fiyat giriniz!")]
        [Range(typeof(decimal), "1", "9999999999", ErrorMessage = "Fiyat 1 TL ile 9.999.999.999 TL arasında olmalıdır!")]
        public decimal? Price { get; set; }

        [Display(Name = "İlan Türü")]
        [Required(ErrorMessage = "İlan türünü seçiniz!")]
        public ListingType? ListingType { get; set; }

        [Display(Name = "İlan Durumu")]
        public ListingStatus Status { get; set; } = ListingStatus.Aktif;

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori seçiniz!")]
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? CategorySlug { get; set; }
        public PropertyKind CategoryKind { get; set; }

        [Display(Name = "Şehir")]
        [Required(ErrorMessage = "Şehir giriniz!")]
        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olmalıdır!")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "İlçe")]
        [Required(ErrorMessage = "İlçe giriniz!")]
        [StringLength(50, ErrorMessage = "İlçe en fazla 50 karakter olmalıdır!")]
        public string District { get; set; } = string.Empty;

        [Display(Name = "Mahalle")]
        [Required(ErrorMessage = "Mahalle giriniz!")]
        [StringLength(100, ErrorMessage = "Mahalle en fazla 100 karakter olmalıdır!")]
        public string Neighborhood { get; set; } = string.Empty;

        [Display(Name = "Adres / Konum Tarifi")]
        [StringLength(250, ErrorMessage = "Adres / konum tarifi en fazla 250 karakter olmalıdır!")]
        public string? Address { get; set; }

        [Display(Name = "Yakın Çevre")]
        [StringLength(500, ErrorMessage = "Yakın çevre bilgisi en fazla 500 karakter olmalıdır!")]
        public string? NearbyPlaces { get; set; }

        [Display(Name = "Brüt m²")]
        [Required(ErrorMessage = "Brüt metrekare giriniz!")]
        [Range(1, 1000000, ErrorMessage = "Metrekare 1 ile 1.000.000 arasında olmalıdır!")]
        public int? GrossArea { get; set; }

        [Display(Name = "Net m²")]
        [Range(1, 1000000, ErrorMessage = "Net metrekare 1 ile 1.000.000 arasında olmalıdır!")]
        public int? NetArea { get; set; }

        [Display(Name = "Oda Sayısı")]
        [StringLength(10, ErrorMessage = "Oda sayısı en fazla 10 karakter olmalıdır (ör. 3+1)!")]
        public string? RoomCount { get; set; }

        [Display(Name = "Banyo Sayısı")]
        [Range(0, 20, ErrorMessage = "Banyo sayısı 0-20 arasında olmalıdır!")]
        public int? BathroomCount { get; set; }

        [Display(Name = "Bina Yaşı")]
        [Range(0, 300, ErrorMessage = "Bina yaşı 0-300 arasında olmalıdır!")]
        public int? BuildingAge { get; set; }

        [Display(Name = "Bulunduğu Kat")]
        [StringLength(30, ErrorMessage = "Bulunduğu kat bilgisi en fazla 30 karakter olmalıdır!")]
        public string? FloorInfo { get; set; }

        [Display(Name = "Kat Sayısı")]
        [Range(1, 200, ErrorMessage = "Kat sayısı 1-200 arasında olmalıdır!")]
        public int? TotalFloors { get; set; }

        [Display(Name = "Isıtma")]
        [StringLength(50, ErrorMessage = "Isıtma bilgisi en fazla 50 karakter olmalıdır!")]
        public string? HeatingType { get; set; }

        [Display(Name = "Balkon")] public bool HasBalcony { get; set; }
        [Display(Name = "Bahçe")] public bool HasGarden { get; set; }
        [Display(Name = "Otopark")] public bool HasParking { get; set; }
        [Display(Name = "Asansör")] public bool HasElevator { get; set; }
        [Display(Name = "Eşyalı")] public bool IsFurnished { get; set; }
        [Display(Name = "Site İçerisinde")] public bool InComplex { get; set; }
        [Display(Name = "Havuz")] public bool HasPool { get; set; }
        [Display(Name = "Güvenlik")] public bool HasSecurity { get; set; }

        [Display(Name = "Aidat (TL)")]
        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Aidat 0-1.000.000 TL arasında olmalıdır!")]
        public decimal? Dues { get; set; }

        [Display(Name = "Depozito (TL)")]
        [Range(typeof(decimal), "0", "100000000", ErrorMessage = "Depozito 0-100.000.000 TL arasında olmalıdır!")]
        public decimal? Deposit { get; set; }

        [Display(Name = "Tapu Durumu")]
        [StringLength(50, ErrorMessage = "Tapu durumu en fazla 50 karakter olmalıdır!")]
        public string? DeedStatus { get; set; }

        [Display(Name = "İmar Durumu")]
        [StringLength(100, ErrorMessage = "İmar durumu en fazla 100 karakter olmalıdır!")]
        public string? ZoningStatus { get; set; }

        [Display(Name = "Vitrinde Göster")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Görüntülenme")]
        public int ViewCount { get; set; }

        public string? CoverPhoto { get; set; }
        public int PhotoCount { get; set; }

        // Yönetici formunda çoklu fotoğraf yükleme
        [Display(Name = "Fotoğraflar")]
        public List<IFormFile>? PhotoFiles { get; set; }

        public List<ListingPhotoModel> Photos { get; set; } = new();
    }
}
