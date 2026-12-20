using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Hocanın projesindeki SeedData uzantı metodu yaklaşımı (modelBuilder.Seed()).
    // HasData ile yazılan kayıtlar Migration dosyasına eklenir; böylece veri tabanı
    // sıfırdan kurulduğunda (Update-Database) roller ve kategoriler yeniden oluşur.
    // Sekiz kurgusal ilan ve yapay zekâ ile üretilmiş fotoğrafları (wwwroot/img/ilanlar) da burada tanımlıdır.
    // Gerçek ilan, gerçek kişi bilgisi, telefon numarası veya e-posta kullanılmaz.
    //
    // Kullanıcı hesapları HasData ile yazılmaz; çünkü parola özeti (hash) Identity'nin PasswordHasher'ı ile
    // çalışma anında üretilmelidir. Demo hesapları aşağıdaki DemoAccounts dizisinde tanımlıdır ve yalnızca
    // Development ortamında Services/AdminSeeder.cs tarafından UserManager.CreateAsync ile oluşturulur.
    public static class SeedData
    {
        public const string AdminRoleId = "a1f0c3b2-0000-4000-8000-000000000001";
        public const string UyeRoleId = "a1f0c3b2-0000-4000-8000-000000000002";
        public const string EditorRoleId = "a1f0c3b2-0000-4000-8000-000000000003";

        // ---------- Yerel eğitim demosu hesapları ----------
        // Yalnızca ASPNETCORE_ENVIRONMENT=Development iken oluşturulur (Production'da oluşturulmaz).
        // Parolalar veri tabanına düz metin olarak değil, Identity'nin PasswordHasher'ı ile özetlenerek yazılır.
        // Aynı kullanıcı adı veya e-posta zaten varsa hesap yeniden oluşturulmaz, parolası da değiştirilmez.
        // Bu parolalar yalnızca bu eğitim projesine özeldir; gerçek bir hesapta kullanılmamalıdır.
        public record DemoAccount(string UserName, string Email, string FullName, string Password, string Role);

        public static readonly DemoAccount[] DemoAccounts =
        {
            new("yonetici", "yonetici@ornek-emlak.test", "Fatma Bozdemir", "Yenişifre3", AppRoles.Admin),
            new("Edaduruu", "editortest@ornek-emlak.test", "Eda Duru", "Yenişifre1", AppRoles.Editor),
            new("Urasbzdmr", "uyetest@ornek-emlak.test", "Uras Bozdemir", "Yenişifre2", AppRoles.Uye)
        };

        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppRole>().HasData(
                new AppRole { Id = AdminRoleId, Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "c0a1b2c3-0001", Description = "Yönetici: yönetim paneline tam erişim" },
                new AppRole { Id = UyeRoleId, Name = "Uye", NormalizedName = "UYE", ConcurrencyStamp = "c0a1b2c3-0002", Description = "Üye: favori, talep ve yorum işlemleri" },
                new AppRole { Id = EditorRoleId, Name = "Editor", NormalizedName = "EDITOR", ConcurrencyStamp = "c0a1b2c3-0003", Description = "Editör: ilan yönetimi ve yorum onayı (kullanıcı, rol, kategori, talep ve mesaj yönetimine erişemez)" }
            );

            var d = new DateTime(2026, 12, 1, 10, 0, 0);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Villa", Slug = "villa", Icon = "fa-swimming-pool", Kind = PropertyKind.Konut, DisplayOrder = 1, Description = "Bahçeli, havuzlu ve geniş yaşam alanlı villalar", Created = d, Updated = d },
                new Category { Id = 2, Name = "Rezidans", Slug = "rezidans", Icon = "fa-hotel", Kind = PropertyKind.Konut, DisplayOrder = 2, Description = "Güvenlikli, sosyal olanaklı rezidans daireleri", Created = d, Updated = d },
                new Category { Id = 3, Name = "Daire", Slug = "daire", Icon = "fa-building", Kind = PropertyKind.Konut, DisplayOrder = 3, Description = "Apartman ve site içi daireler", Created = d, Updated = d },
                new Category { Id = 4, Name = "Ofis", Slug = "ofis", Icon = "fa-briefcase", Kind = PropertyKind.IsYeri, DisplayOrder = 4, Description = "Plaza katları ve cadde üzeri ofisler", Created = d, Updated = d },
                new Category { Id = 5, Name = "Dükkan / Mağaza", Slug = "dukkan-magaza", Icon = "fa-store", Kind = PropertyKind.IsYeri, DisplayOrder = 5, Description = "Cadde ve çarşı içi dükkan ve mağazalar", Created = d, Updated = d },
                new Category { Id = 6, Name = "Müstakil Ev", Slug = "mustakil-ev", Icon = "fa-home", Kind = PropertyKind.Konut, DisplayOrder = 6, Description = "Bahçeli müstakil evler", Created = d, Updated = d },
                new Category { Id = 7, Name = "Arsa", Slug = "arsa", Icon = "fa-map-marked-alt", Kind = PropertyKind.Arsa, DisplayOrder = 7, Description = "İmarlı arsa ve tarlalar", Created = d, Updated = d },
                new Category { Id = 8, Name = "Yazlık", Slug = "yazlik", Icon = "fa-umbrella-beach", Kind = PropertyKind.Konut, DisplayOrder = 8, Description = "Denize yakın yazlık evler", Created = d, Updated = d }
            );

            // Öğrencinin hazırladığı 8 kurgusal örnek ilan (her kategoride bir ilan; 4 satılık, 4 kiralık).
            // Sabit Id'ler sayesinde migration yalnızca bir kez uygulanır; aynı ilan tekrar eklenmez.
            modelBuilder.Entity<Listing>().HasData(Listings());
            modelBuilder.Entity<ListingPhoto>().HasData(Photos());
        }

        private const string Demo = "\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.";
        private const string Konum = "Temsilî konum";

        private static Listing[] Listings()
        {
            DateTime T(int h) => new DateTime(2026, 12, 19, h, 0, 0);
            return new[]
            {
                new Listing
                {
                    Id = 1, ListingNo = "EP100001", CategoryId = 1, ListingType = ListingType.Satilik, Status = ListingStatus.Aktif, IsFeatured = true,
                    Title = "Antalya'da Özel Havuzlu ve Bahçeli Lüks 5+1 Villa", Price = 32500000m,
                    City = "Antalya", District = "Döşemealtı", Neighborhood = Konum,
                    GrossArea = 420, NetArea = 350, RoomCount = "5+1", BathroomCount = 3, BuildingAge = 1, FloorInfo = "Dubleks", TotalFloors = 2,
                    HeatingType = "Yerden ısıtma", IsFurnished = true, HasBalcony = true, HasParking = true, HasPool = true, HasGarden = true,
                    DeedStatus = "Temsilî bilgi",
                    Description = "Antalya'nın huzurlu yaşam bölgelerinden Döşemealtı'nda, modern mimarisi ve geniş yaşam alanlarıyla öne çıkan bu özel villa, konforlu ve ayrıcalıklı bir yaşam sunmaktadır.\n\nİki katlı olarak tasarlanan villa; beş geniş oda, ferah salon, modern mutfak ve şık banyolardan oluşmaktadır. Geniş cam yüzeyler sayesinde doğal gün ışığından maksimum düzeyde yararlanılmaktadır.\n\nÖzel yüzme havuzu, peyzaj düzenlemesi yapılmış bahçesi, geniş terası ve otopark alanıyla hem aile yaşamına hem de misafir ağırlamaya uygun bir yaşam alanı sunar.\n\nKaliteli malzemeler, doğal ahşap detaylar ve modern dekorasyonuyla estetik ve konfor bir araya getirilmiştir.\n\nEk bilgiler: Arsa alanı 750 m² · Özel havuz · Peyzajlı bahçe · Geniş teras" + Demo,
                    Created = T(9), Updated = T(9)
                },
                new Listing
                {
                    Id = 2, ListingNo = "EP100002", CategoryId = 2, ListingType = ListingType.Kiralik, Status = ListingStatus.Aktif, IsFeatured = true,
                    Title = "Konyaaltı'nda Deniz Manzaralı Eşyalı 2+1 Lüks Rezidans", Price = 65000m,
                    City = "Antalya", District = "Konyaaltı", Neighborhood = Konum,
                    GrossArea = 145, NetArea = 120, RoomCount = "2+1", BathroomCount = 1, BuildingAge = 2, FloorInfo = "8. kat", TotalFloors = 12,
                    HeatingType = "Merkezi sistem", IsFurnished = true, HasBalcony = true, HasElevator = true, HasParking = true, InComplex = true, HasPool = true, HasSecurity = true,
                    Description = "Konyaaltı'nın seçkin yaşam bölgelerinden birinde yer alan bu deniz manzaralı rezidans, şehir hayatının avantajlarını modern yaşam konforuyla birleştirmektedir.\n\nSekizinci katta bulunan daire, panoramik pencereleri ve geniş balkonuyla etkileyici bir manzara sunmaktadır. Modern mobilyalarla dekore edilen salon, fonksiyonel mutfak ve konforlu yatak odaları taşınmaya hazır bir yaşam alanı oluşturmaktadır.\n\nRezidans bünyesindeki yüzme havuzu, fitness salonu, kapalı otopark ve güvenlik hizmetleri günlük yaşamı daha konforlu hale getirmektedir.\n\nEk bilgiler: Kapalı otopark · 7/24 güvenlik · Ortak yüzme havuzu · Fitness salonu" + Demo,
                    Created = T(10), Updated = T(10)
                },
                new Listing
                {
                    Id = 3, ListingNo = "EP100003", CategoryId = 3, ListingType = ListingType.Satilik, Status = ListingStatus.Aktif,
                    Title = "Karşıyaka'da Geniş Balkonlu Modern 3+1 Aile Dairesi", Price = 8750000m,
                    City = "İzmir", District = "Karşıyaka", Neighborhood = Konum,
                    GrossArea = 165, NetArea = 140, RoomCount = "3+1", BathroomCount = 1, BuildingAge = 3, FloorInfo = "4. kat", TotalFloors = 6,
                    HeatingType = "Doğalgaz kombi", IsFurnished = false, HasBalcony = true, HasElevator = true, HasParking = true,
                    DeedStatus = "Temsilî bilgi",
                    Description = "İzmir Karşıyaka'da bulunan bu modern 3+1 daire, geniş ve kullanışlı oda düzeniyle aile yaşamına uygun olarak tasarlanmıştır.\n\nDoğal ışık alan ferah salonu, modern mutfağı, ebeveyn yatak odası, çocuk odası ve çalışma odasıyla günlük yaşamın ihtiyaçlarına cevap vermektedir.\n\nGeniş balkon, kaliteli zemin kaplamaları ve modern iç mekân detayları dairenin yaşam konforunu artırmaktadır. Asansör ve kapalı otopark gibi olanaklar da bulunmaktadır.\n\nGörsellerdeki mobilyalar örnek dekorasyon amaçlıdır. Daire eşyasız olarak satışa sunulmaktadır.\n\nEk bilgiler: Kapalı otopark · Asansör · Geniş balkon" + Demo,
                    Created = T(11), Updated = T(11)
                },
                new Listing
                {
                    Id = 4, ListingNo = "EP100004", CategoryId = 4, ListingType = ListingType.Kiralik, Status = ListingStatus.Aktif,
                    Title = "Şişli'de Prestijli İş Merkezinde Modern Kiralık Ofis", Price = 85000m,
                    City = "İstanbul", District = "Şişli", Neighborhood = Konum,
                    GrossArea = 180, NetArea = 155, BuildingAge = 4, FloorInfo = "5. kat", TotalFloors = 10,
                    HeatingType = "Merkezi klima", IsFurnished = true, HasElevator = true, HasParking = true, HasSecurity = true,
                    Description = "İstanbul'un önemli iş bölgelerinden Şişli'de bulunan bu modern ofis, profesyonel çalışma ortamı arayan şirketler ve girişimler için tasarlanmıştır.\n\nGeniş açık çalışma alanı, yönetici odası, toplantı salonu, resepsiyon ve dinlenme alanlarıyla iş hayatının farklı ihtiyaçlarına cevap vermektedir.\n\nCam bölmeler, modern ofis mobilyaları ve doğal gün ışığı alan çalışma alanları verimli ve prestijli bir ortam oluşturmaktadır.\n\nMerkezi klima, kapalı otopark, asansör ve güvenlik hizmetleriyle konforlu bir çalışma deneyimi sunmaktadır.\n\nEk bilgiler: Kapalı otopark · 7/24 güvenlik · Eşyalı (ofis mobilyaları)" + Demo,
                    Created = T(12), Updated = T(12)
                },
                new Listing
                {
                    Id = 5, ListingNo = "EP100005", CategoryId = 5, ListingType = ListingType.Kiralik, Status = ListingStatus.Aktif,
                    Title = "Kadıköy'de Cadde Üzeri Geniş Vitrinli Kiralık Mağaza", Price = 120000m,
                    City = "İstanbul", District = "Kadıköy", Neighborhood = Konum,
                    GrossArea = 220, NetArea = 195, BuildingAge = 3, FloorInfo = "Zemin kat",
                    HeatingType = "Klima",
                    Description = "Kadıköy'de hareketli bir alışveriş caddesi üzerinde bulunan bu geniş vitrinli mağaza, farklı sektörlerde faaliyet göstermek isteyen işletmeler için uygun bir ticari alan sunmaktadır.\n\nGeniş cam cephesi, yüksek tavanı ve açık plan satış alanıyla ürün sergilemeye elverişli bir yapıya sahiptir.\n\nModern aydınlatma sistemi, kullanışlı depo alanı, personel bölümü ve lavabo olanakları işletmenin günlük ihtiyaçlarını karşılayacak şekilde tasarlanmıştır.\n\nGiyim, dekorasyon, aksesuar ve çeşitli perakende sektörlerine uygun olan mağaza boş ve kullanıma hazır olarak kiralanmaktadır.\n\nEk bilgiler: Vitrin genişliği 10 m · Tavan yüksekliği 4,5 m · Depo var · Kullanım durumu: Boş · Cephe: Cadde üzeri" + Demo,
                    Created = T(13), Updated = T(13)
                },
                new Listing
                {
                    Id = 6, ListingNo = "EP100006", CategoryId = 6, ListingType = ListingType.Satilik, Status = ListingStatus.Aktif, IsFeatured = true,
                    Title = "Urla'da Geniş Bahçeli ve Ferah 4+1 Müstakil Ev", Price = 15750000m,
                    City = "İzmir", District = "Urla", Neighborhood = Konum,
                    GrossArea = 240, NetArea = 205, RoomCount = "4+1", BathroomCount = 2, BuildingAge = 3, FloorInfo = "Dubleks", TotalFloors = 2,
                    HeatingType = "Klima", IsFurnished = true, HasGarden = true, HasBalcony = true, HasParking = true,
                    DeedStatus = "Temsilî bilgi",
                    Description = "İzmir Urla'nın sakin ve doğayla iç içe yaşam atmosferinde bulunan bu müstakil ev, şehir yoğunluğundan uzaklaşmak isteyen aileler için konforlu bir yaşam alanı sunmaktadır.\n\nDört yatak odası, geniş salonu, modern mutfağı ve kullanışlı iç mekân düzeniyle aile yaşamına uygundur.\n\nÖzel bahçesi, açık hava oturma alanları ve doğal peyzaj detayları sayesinde yıl boyunca keyifli vakit geçirme imkânı sunmaktadır.\n\nModern mimariyle sıcak ev atmosferini birleştiren müstakil ev, huzurlu ve bağımsız bir yaşam arayanlar için tasarlanmıştır.\n\nEk bilgiler: Arsa alanı 500 m² · Özel bahçe · Açık hava oturma alanları" + Demo,
                    Created = T(14), Updated = T(14)
                },
                new Listing
                {
                    Id = 7, ListingNo = "EP100007", CategoryId = 7, ListingType = ListingType.Satilik, Status = ListingStatus.Aktif,
                    Title = "Döşemealtı'nda Konut İmarlı 850 m² Satılık Arsa", Price = 6800000m,
                    City = "Antalya", District = "Döşemealtı", Neighborhood = Konum,
                    GrossArea = 850, HasParking = true,
                    ZoningStatus = "Konut imarlı", DeedStatus = "Müstakil tapu",
                    Description = "Antalya Döşemealtı'nda, doğayla iç içe ve gelişime açık bir bölgede yer alan 850 m² büyüklüğündeki arsa, müstakil konut projeleri için uygun bir alan sunmaktadır.\n\nDüz arazi yapısı, yol bağlantısı ve çevresindeki yerleşim alanlarıyla dikkat çekmektedir.\n\nGeniş yüzölçümü sayesinde bahçeli konut projelerinin planlanmasına elverişli bir yapıdadır.\n\nArsa sınırları, imar bilgileri, tapu durumu ve altyapı özellikleri bu eğitim projesi için oluşturulmuş tamamen temsilî bilgilerdir. Gerçek bir parseli ifade etmemektedir.\n\nEk bilgiler: m² fiyatı 8.000 TL · Arazi yapısı: Düz · Yol cephesi var · Elektrik altyapısı mevcut · Su altyapısı mevcut" + Demo,
                    Created = T(15), Updated = T(15)
                },
                new Listing
                {
                    Id = 8, ListingNo = "EP100008", CategoryId = 8, ListingType = ListingType.Kiralik, Status = ListingStatus.Aktif, IsFeatured = true,
                    Title = "Bodrum'da Deniz Manzaralı, Havuzlu 3+1 Kiralık Yazlık", Price = 95000m,
                    City = "Muğla", District = "Bodrum", Neighborhood = Konum,
                    GrossArea = 190, NetArea = 160, RoomCount = "3+1", BathroomCount = 1, BuildingAge = 4, FloorInfo = "Dubleks", TotalFloors = 2,
                    HeatingType = "Klima (ısıtma ve soğutma)", IsFurnished = true, HasPool = true, HasGarden = true, HasBalcony = true,
                    Description = "Bodrum'un eşsiz Ege atmosferinden ilham alınarak tasarlanan bu deniz manzaralı yazlık, huzurlu ve konforlu bir tatil deneyimi sunmaktadır.\n\nAkdeniz mimarisine sahip iki katlı yapısı, beyaz cepheleri, doğal ahşap detayları ve ferah iç mekânlarıyla sıcak bir yazlık atmosferi oluşturmaktadır.\n\nÜç yatak odası, modern mutfağı, geniş salonu ve deniz manzaralı açık yaşam alanlarıyla ailelerin rahatça konaklayabileceği bir düzen sunmaktadır.\n\nÖzel yüzme havuzu, peyzajlı bahçesi ve açık hava oturma alanları yaz aylarında keyifli vakit geçirmek için idealdir.\n\nEk bilgiler: Özel havuz · Teras · Peyzajlı bahçe · Deniz manzarası" + Demo,
                    Created = T(16), Updated = T(16)
                }
            };
        }

        // Fotoğraflar wwwroot/img/ilanlar/{klasör}/01.jpg ... sırasıyla; 01.jpg kapak görselidir.
        private static ListingPhoto[] Photos()
        {
            const string ai = "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)";
            var sets = new (int ListingId, string Folder, string[] Captions)[]
            {
                (1, "villa-dosemealti", new[] { "Havuz ve villa genel görünüm", "Ön cephe", "Peyzajlı bahçe", "Pergolalı otopark alanı", "Yüksek tavanlı salon", "Salon ve merdiven", "Ada mutfak", "Mutfak ve yemek alanı", "Çalışma alanı", "Ebeveyn yatak odası", "Yatak odası", "Yatak odası", "Misafir yatak odası", "Banyo", "Havuz manzaralı teras" }),
                (2, "rezidans-konyaalti", new[] { "Rezidans dış cephe", "Deniz manzaralı balkon", "Deniz manzaralı salon", "Salon ve yemek alanı", "Mutfak", "Mutfak ve kahvaltı alanı", "Deniz manzaralı yatak odası", "Yatak odası giyinme alanı", "Yatak odası", "Yatak odası (farklı açı)", "Banyo", "Rezidans lobisi", "Ortak yüzme havuzu", "Fitness salonu", "Kapalı otopark" }),
                (3, "daire-karsiyaka", new[] { "Bina dış cephe", "Bina girişi", "Salon", "Salon ve yemek alanı", "Mutfak", "Mutfak (farklı açı)", "Ebeveyn yatak odası", "Yatak odası", "Çocuk odası", "Çocuk odası ve dolap", "Çalışma odası", "Çalışma ve oturma köşesi", "Banyo", "Geniş balkon", "Kapalı otopark" }),
                (4, "ofis-sisli", new[] { "İş merkezi dış cephe", "Bina lobisi", "Resepsiyon", "Açık çalışma alanı", "Açık çalışma alanı (farklı açı)", "Yönetici odası", "Yönetici odası (farklı açı)", "Toplantı salonu", "Mutfak ve dinlenme alanı", "Lavabo" }),
                (5, "magaza-kadikoy", new[] { "Cadde üzeri vitrinli cephe", "Camlı mağaza cephesi", "Mağaza girişi", "Açık plan satış alanı", "Satış alanı (farklı açı)", "Geniş iç mekân" }),
                (6, "mustakil-urla", new[] { "Bahçe ve ev genel görünüm", "Bahçe ve dış mekân", "Salon", "Mutfak", "Yatak odası", "Banyo" }),
                (7, "arsa-dosemealti", new[] { "Arsa genel görünüm", "Çitli arsa sınırı", "Arsa ve çevre manzarası" }),
                (8, "yazlik-bodrum", new[] { "Bahçe ve yazlık genel görünüm", "Özel havuz", "Salon", "Mutfak ve deniz manzaralı teras", "Yatak odası", "İki yataklı oda" })
            };
            var list = new List<ListingPhoto>();
            var id = 1;
            var d = new DateTime(2026, 12, 19, 9, 0, 0);
            foreach (var s in sets)
            {
                for (var i = 0; i < s.Captions.Length; i++)
                {
                    list.Add(new ListingPhoto
                    {
                        Id = id++, ListingId = s.ListingId, FilePath = $"img/ilanlar/{s.Folder}/{i + 1:D2}.jpg",
                        Caption = s.Captions[i], DisplayOrder = i + 1, IsCover = i == 0, Credit = ai, Created = d, Updated = d
                    });
                }
            }
            return list.ToArray();
        }
    }
}
