using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class OgrenciIlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "Address", "BathroomCount", "BuildingAge", "CategoryId", "City", "Created", "DeedStatus", "Deposit", "Description", "District", "Dues", "FloorInfo", "GrossArea", "HasBalcony", "HasElevator", "HasGarden", "HasParking", "HasPool", "HasSecurity", "HeatingType", "InComplex", "IsActive", "IsFeatured", "IsFurnished", "ListingNo", "ListingType", "NearbyPlaces", "Neighborhood", "NetArea", "Price", "RoomCount", "Status", "Title", "TotalFloors", "Updated", "ViewCount", "ZoningStatus" },
                values: new object[,]
                {
                    { 1, null, 3, 1, 1, "Antalya", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Temsilî bilgi", null, "Antalya'nın huzurlu yaşam bölgelerinden Döşemealtı'nda, modern mimarisi ve geniş yaşam alanlarıyla öne çıkan bu özel villa, konforlu ve ayrıcalıklı bir yaşam sunmaktadır.\n\nİki katlı olarak tasarlanan villa; beş geniş oda, ferah salon, modern mutfak ve şık banyolardan oluşmaktadır. Geniş cam yüzeyler sayesinde doğal gün ışığından maksimum düzeyde yararlanılmaktadır.\n\nÖzel yüzme havuzu, peyzaj düzenlemesi yapılmış bahçesi, geniş terası ve otopark alanıyla hem aile yaşamına hem de misafir ağırlamaya uygun bir yaşam alanı sunar.\n\nKaliteli malzemeler, doğal ahşap detaylar ve modern dekorasyonuyla estetik ve konfor bir araya getirilmiştir.\n\nEk bilgiler: Arsa alanı 750 m² · Özel havuz · Peyzajlı bahçe · Geniş teras\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Döşemealtı", null, "Dubleks", 420, true, false, true, true, true, false, "Yerden ısıtma", false, true, true, true, "EP100001", 1, null, "Temsilî konum", 350, 32500000m, "5+1", 1, "Antalya'da Özel Havuzlu ve Bahçeli Lüks 5+1 Villa", 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 2, null, 1, 2, 2, "Antalya", new DateTime(2026, 12, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Konyaaltı'nın seçkin yaşam bölgelerinden birinde yer alan bu deniz manzaralı rezidans, şehir hayatının avantajlarını modern yaşam konforuyla birleştirmektedir.\n\nSekizinci katta bulunan daire, panoramik pencereleri ve geniş balkonuyla etkileyici bir manzara sunmaktadır. Modern mobilyalarla dekore edilen salon, fonksiyonel mutfak ve konforlu yatak odaları taşınmaya hazır bir yaşam alanı oluşturmaktadır.\n\nRezidans bünyesindeki yüzme havuzu, fitness salonu, kapalı otopark ve güvenlik hizmetleri günlük yaşamı daha konforlu hale getirmektedir.\n\nEk bilgiler: Kapalı otopark · 7/24 güvenlik · Ortak yüzme havuzu · Fitness salonu\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Konyaaltı", null, "8. kat", 145, true, true, false, true, true, true, "Merkezi sistem", true, true, true, true, "EP100002", 2, null, "Temsilî konum", 120, 65000m, "2+1", 1, "Konyaaltı'nda Deniz Manzaralı Eşyalı 2+1 Lüks Rezidans", 12, new DateTime(2026, 12, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 3, null, 1, 3, 3, "İzmir", new DateTime(2026, 12, 19, 11, 0, 0, 0, DateTimeKind.Unspecified), "Temsilî bilgi", null, "İzmir Karşıyaka'da bulunan bu modern 3+1 daire, geniş ve kullanışlı oda düzeniyle aile yaşamına uygun olarak tasarlanmıştır.\n\nDoğal ışık alan ferah salonu, modern mutfağı, ebeveyn yatak odası, çocuk odası ve çalışma odasıyla günlük yaşamın ihtiyaçlarına cevap vermektedir.\n\nGeniş balkon, kaliteli zemin kaplamaları ve modern iç mekân detayları dairenin yaşam konforunu artırmaktadır. Asansör ve kapalı otopark gibi olanaklar da bulunmaktadır.\n\nGörsellerdeki mobilyalar örnek dekorasyon amaçlıdır. Daire eşyasız olarak satışa sunulmaktadır.\n\nEk bilgiler: Kapalı otopark · Asansör · Geniş balkon\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Karşıyaka", null, "4. kat", 165, true, true, false, true, false, false, "Doğalgaz kombi", false, true, false, false, "EP100003", 1, null, "Temsilî konum", 140, 8750000m, "3+1", 1, "Karşıyaka'da Geniş Balkonlu Modern 3+1 Aile Dairesi", 6, new DateTime(2026, 12, 19, 11, 0, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 4, null, null, 4, 4, "İstanbul", new DateTime(2026, 12, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), null, null, "İstanbul'un önemli iş bölgelerinden Şişli'de bulunan bu modern ofis, profesyonel çalışma ortamı arayan şirketler ve girişimler için tasarlanmıştır.\n\nGeniş açık çalışma alanı, yönetici odası, toplantı salonu, resepsiyon ve dinlenme alanlarıyla iş hayatının farklı ihtiyaçlarına cevap vermektedir.\n\nCam bölmeler, modern ofis mobilyaları ve doğal gün ışığı alan çalışma alanları verimli ve prestijli bir ortam oluşturmaktadır.\n\nMerkezi klima, kapalı otopark, asansör ve güvenlik hizmetleriyle konforlu bir çalışma deneyimi sunmaktadır.\n\nEk bilgiler: Kapalı otopark · 7/24 güvenlik · Eşyalı (ofis mobilyaları)\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Şişli", null, "5. kat", 180, false, true, false, true, false, true, "Merkezi klima", false, true, false, true, "EP100004", 2, null, "Temsilî konum", 155, 85000m, null, 1, "Şişli'de Prestijli İş Merkezinde Modern Kiralık Ofis", 10, new DateTime(2026, 12, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 5, null, null, 3, 5, "İstanbul", new DateTime(2026, 12, 19, 13, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Kadıköy'de hareketli bir alışveriş caddesi üzerinde bulunan bu geniş vitrinli mağaza, farklı sektörlerde faaliyet göstermek isteyen işletmeler için uygun bir ticari alan sunmaktadır.\n\nGeniş cam cephesi, yüksek tavanı ve açık plan satış alanıyla ürün sergilemeye elverişli bir yapıya sahiptir.\n\nModern aydınlatma sistemi, kullanışlı depo alanı, personel bölümü ve lavabo olanakları işletmenin günlük ihtiyaçlarını karşılayacak şekilde tasarlanmıştır.\n\nGiyim, dekorasyon, aksesuar ve çeşitli perakende sektörlerine uygun olan mağaza boş ve kullanıma hazır olarak kiralanmaktadır.\n\nEk bilgiler: Vitrin genişliği 10 m · Tavan yüksekliği 4,5 m · Depo var · Kullanım durumu: Boş · Cephe: Cadde üzeri\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Kadıköy", null, "Zemin kat", 220, false, false, false, false, false, false, "Klima", false, true, false, false, "EP100005", 2, null, "Temsilî konum", 195, 120000m, null, 1, "Kadıköy'de Cadde Üzeri Geniş Vitrinli Kiralık Mağaza", null, new DateTime(2026, 12, 19, 13, 0, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 6, null, 2, 3, 6, "İzmir", new DateTime(2026, 12, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), "Temsilî bilgi", null, "İzmir Urla'nın sakin ve doğayla iç içe yaşam atmosferinde bulunan bu müstakil ev, şehir yoğunluğundan uzaklaşmak isteyen aileler için konforlu bir yaşam alanı sunmaktadır.\n\nDört yatak odası, geniş salonu, modern mutfağı ve kullanışlı iç mekân düzeniyle aile yaşamına uygundur.\n\nÖzel bahçesi, açık hava oturma alanları ve doğal peyzaj detayları sayesinde yıl boyunca keyifli vakit geçirme imkânı sunmaktadır.\n\nModern mimariyle sıcak ev atmosferini birleştiren müstakil ev, huzurlu ve bağımsız bir yaşam arayanlar için tasarlanmıştır.\n\nEk bilgiler: Arsa alanı 500 m² · Özel bahçe · Açık hava oturma alanları\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Urla", null, "Dubleks", 240, true, false, true, true, false, false, "Klima", false, true, true, true, "EP100006", 1, null, "Temsilî konum", 205, 15750000m, "4+1", 1, "Urla'da Geniş Bahçeli ve Ferah 4+1 Müstakil Ev", 2, new DateTime(2026, 12, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 7, null, null, null, 7, "Antalya", new DateTime(2026, 12, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), "Müstakil tapu", null, "Antalya Döşemealtı'nda, doğayla iç içe ve gelişime açık bir bölgede yer alan 850 m² büyüklüğündeki arsa, müstakil konut projeleri için uygun bir alan sunmaktadır.\n\nDüz arazi yapısı, yol bağlantısı ve çevresindeki yerleşim alanlarıyla dikkat çekmektedir.\n\nGeniş yüzölçümü sayesinde bahçeli konut projelerinin planlanmasına elverişli bir yapıdadır.\n\nArsa sınırları, imar bilgileri, tapu durumu ve altyapı özellikleri bu eğitim projesi için oluşturulmuş tamamen temsilî bilgilerdir. Gerçek bir parseli ifade etmemektedir.\n\nEk bilgiler: m² fiyatı 8.000 TL · Arazi yapısı: Düz · Yol cephesi var · Elektrik altyapısı mevcut · Su altyapısı mevcut\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Döşemealtı", null, null, 850, false, false, false, true, false, false, null, false, true, false, false, "EP100007", 1, null, "Temsilî konum", null, 6800000m, null, 1, "Döşemealtı'nda Konut İmarlı 850 m² Satılık Arsa", null, new DateTime(2026, 12, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), 0, "Konut imarlı" },
                    { 8, null, 1, 4, 8, "Muğla", new DateTime(2026, 12, 19, 16, 0, 0, 0, DateTimeKind.Unspecified), null, null, "Bodrum'un eşsiz Ege atmosferinden ilham alınarak tasarlanan bu deniz manzaralı yazlık, huzurlu ve konforlu bir tatil deneyimi sunmaktadır.\n\nAkdeniz mimarisine sahip iki katlı yapısı, beyaz cepheleri, doğal ahşap detayları ve ferah iç mekânlarıyla sıcak bir yazlık atmosferi oluşturmaktadır.\n\nÜç yatak odası, modern mutfağı, geniş salonu ve deniz manzaralı açık yaşam alanlarıyla ailelerin rahatça konaklayabileceği bir düzen sunmaktadır.\n\nÖzel yüzme havuzu, peyzajlı bahçesi ve açık hava oturma alanları yaz aylarında keyifli vakit geçirmek için idealdir.\n\nEk bilgiler: Özel havuz · Teras · Peyzajlı bahçe · Deniz manzarası\n\nBu ilan eğitim amaçlı hazırlanmış tamamen kurgusal bir örnektir; gerçek bir mülkü, adresi veya mülk sahibini ifade etmez.", "Bodrum", null, "Dubleks", 190, true, false, true, false, true, false, "Klima (ısıtma ve soğutma)", false, true, true, true, "EP100008", 2, null, "Temsilî konum", 160, 95000m, "3+1", 1, "Bodrum'da Deniz Manzaralı, Havuzlu 3+1 Kiralık Yazlık", 2, new DateTime(2026, 12, 19, 16, 0, 0, 0, DateTimeKind.Unspecified), 0, null }
                });

            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "Caption", "Created", "Credit", "DisplayOrder", "FilePath", "IsActive", "IsCover", "ListingId", "Updated" },
                values: new object[,]
                {
                    { 1, "Havuz ve villa genel görünüm", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/villa-dosemealti/01.jpg", true, true, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Ön cephe", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/villa-dosemealti/02.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Peyzajlı bahçe", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/villa-dosemealti/03.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "Pergolalı otopark alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/villa-dosemealti/04.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Yüksek tavanlı salon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/villa-dosemealti/05.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Salon ve merdiven", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/villa-dosemealti/06.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Ada mutfak", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 7, "img/ilanlar/villa-dosemealti/07.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "Mutfak ve yemek alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 8, "img/ilanlar/villa-dosemealti/08.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Çalışma alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 9, "img/ilanlar/villa-dosemealti/09.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "Ebeveyn yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 10, "img/ilanlar/villa-dosemealti/10.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "Yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 11, "img/ilanlar/villa-dosemealti/11.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "Yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 12, "img/ilanlar/villa-dosemealti/12.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "Misafir yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 13, "img/ilanlar/villa-dosemealti/13.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "Banyo", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 14, "img/ilanlar/villa-dosemealti/14.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "Havuz manzaralı teras", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 15, "img/ilanlar/villa-dosemealti/15.jpg", true, false, 1, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "Rezidans dış cephe", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/rezidans-konyaalti/01.jpg", true, true, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "Deniz manzaralı balkon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/rezidans-konyaalti/02.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "Deniz manzaralı salon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/rezidans-konyaalti/03.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, "Salon ve yemek alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/rezidans-konyaalti/04.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "Mutfak", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/rezidans-konyaalti/05.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, "Mutfak ve kahvaltı alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/rezidans-konyaalti/06.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, "Deniz manzaralı yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 7, "img/ilanlar/rezidans-konyaalti/07.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, "Yatak odası giyinme alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 8, "img/ilanlar/rezidans-konyaalti/08.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, "Yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 9, "img/ilanlar/rezidans-konyaalti/09.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, "Yatak odası (farklı açı)", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 10, "img/ilanlar/rezidans-konyaalti/10.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, "Banyo", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 11, "img/ilanlar/rezidans-konyaalti/11.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, "Rezidans lobisi", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 12, "img/ilanlar/rezidans-konyaalti/12.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, "Ortak yüzme havuzu", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 13, "img/ilanlar/rezidans-konyaalti/13.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 29, "Fitness salonu", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 14, "img/ilanlar/rezidans-konyaalti/14.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, "Kapalı otopark", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 15, "img/ilanlar/rezidans-konyaalti/15.jpg", true, false, 2, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, "Bina dış cephe", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/daire-karsiyaka/01.jpg", true, true, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, "Bina girişi", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/daire-karsiyaka/02.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 33, "Salon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/daire-karsiyaka/03.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, "Salon ve yemek alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/daire-karsiyaka/04.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 35, "Mutfak", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/daire-karsiyaka/05.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, "Mutfak (farklı açı)", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/daire-karsiyaka/06.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 37, "Ebeveyn yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 7, "img/ilanlar/daire-karsiyaka/07.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 38, "Yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 8, "img/ilanlar/daire-karsiyaka/08.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 39, "Çocuk odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 9, "img/ilanlar/daire-karsiyaka/09.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, "Çocuk odası ve dolap", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 10, "img/ilanlar/daire-karsiyaka/10.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 41, "Çalışma odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 11, "img/ilanlar/daire-karsiyaka/11.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 42, "Çalışma ve oturma köşesi", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 12, "img/ilanlar/daire-karsiyaka/12.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 43, "Banyo", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 13, "img/ilanlar/daire-karsiyaka/13.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 44, "Geniş balkon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 14, "img/ilanlar/daire-karsiyaka/14.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 45, "Kapalı otopark", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 15, "img/ilanlar/daire-karsiyaka/15.jpg", true, false, 3, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 46, "İş merkezi dış cephe", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/ofis-sisli/01.jpg", true, true, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 47, "Bina lobisi", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/ofis-sisli/02.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 48, "Resepsiyon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/ofis-sisli/03.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 49, "Açık çalışma alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/ofis-sisli/04.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 50, "Açık çalışma alanı (farklı açı)", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/ofis-sisli/05.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 51, "Yönetici odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/ofis-sisli/06.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 52, "Yönetici odası (farklı açı)", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 7, "img/ilanlar/ofis-sisli/07.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 53, "Toplantı salonu", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 8, "img/ilanlar/ofis-sisli/08.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 54, "Mutfak ve dinlenme alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 9, "img/ilanlar/ofis-sisli/09.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 55, "Lavabo", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 10, "img/ilanlar/ofis-sisli/10.jpg", true, false, 4, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 56, "Cadde üzeri vitrinli cephe", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/magaza-kadikoy/01.jpg", true, true, 5, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 57, "Camlı mağaza cephesi", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/magaza-kadikoy/02.jpg", true, false, 5, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 58, "Mağaza girişi", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/magaza-kadikoy/03.jpg", true, false, 5, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 59, "Açık plan satış alanı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/magaza-kadikoy/04.jpg", true, false, 5, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 60, "Satış alanı (farklı açı)", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/magaza-kadikoy/05.jpg", true, false, 5, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 61, "Geniş iç mekân", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/magaza-kadikoy/06.jpg", true, false, 5, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 62, "Bahçe ve ev genel görünüm", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/mustakil-urla/01.jpg", true, true, 6, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 63, "Bahçe ve dış mekân", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/mustakil-urla/02.jpg", true, false, 6, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 64, "Salon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/mustakil-urla/03.jpg", true, false, 6, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 65, "Mutfak", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/mustakil-urla/04.jpg", true, false, 6, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 66, "Yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/mustakil-urla/05.jpg", true, false, 6, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 67, "Banyo", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/mustakil-urla/06.jpg", true, false, 6, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 68, "Arsa genel görünüm", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/arsa-dosemealti/01.jpg", true, true, 7, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 69, "Çitli arsa sınırı", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/arsa-dosemealti/02.jpg", true, false, 7, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 70, "Arsa ve çevre manzarası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/arsa-dosemealti/03.jpg", true, false, 7, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 71, "Bahçe ve yazlık genel görünüm", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 1, "img/ilanlar/yazlik-bodrum/01.jpg", true, true, 8, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 72, "Özel havuz", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 2, "img/ilanlar/yazlik-bodrum/02.jpg", true, false, 8, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 73, "Salon", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 3, "img/ilanlar/yazlik-bodrum/03.jpg", true, false, 8, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 74, "Mutfak ve deniz manzaralı teras", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 4, "img/ilanlar/yazlik-bodrum/04.jpg", true, false, 8, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 75, "Yatak odası", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 5, "img/ilanlar/yazlik-bodrum/05.jpg", true, false, 8, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 76, "İki yataklı oda", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yapay zekâ ile oluşturulmuş temsilî görsel (öğrenci tarafından hazırlandı)", 6, "img/ilanlar/yazlik-bodrum/06.jpg", true, false, 8, new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
