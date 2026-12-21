# Emlak Portalı – ASP.NET Core MVC Final Projesi

**Akdeniz Üniversitesi · Bilgisayar Programcılığı · İnternet Programcılığı I** dersi final projesi (Konu 5: Emlak Portalı).

![Emlak Portalı ana sayfa](docs/screenshots/01-ana-sayfa.jpg)

| | |
|---|---|
| **Çatı** | ASP.NET Core MVC · .NET 8.0 (LTS) · C# |
| **Veri tabanı** | Microsoft SQL Server · Entity Framework Core 8 (Code First + Migration) |
| **Öne çıkan teknikler** | Generic Repository · AutoMapper · ASP.NET Core Identity · Rol tabanlı yetkilendirme · jQuery AJAX · SignalR |
| **Arayüz** | Bootstrap 5 (kullanıcı arayüzü) · SB Admin 2 / Bootstrap 4 (yönetim paneli) |

> **Eğitim amaçlı proje:** Bu uygulama yalnızca ders kapsamında hazırlanmıştır; gerçek bir emlak hizmeti değildir.
> - Sitedeki **ilanlar, fiyatlar ve adresler kurgusaldır**.
> - İlan **fotoğraflarının tamamı yapay zekâ ile üretilmiştir** ve gerçek bir mülkü göstermez.
> - Sitede ödeme veya sepet yoktur; "talep" yalnızca yöneticiye iletilen bir başvurudur.
> - Gerçek e-posta, SMS veya WhatsApp gönderimi yapılmaz; iletişim formu mesajları yalnızca veri tabanına kaydedilir.

---

## İçindekiler

1. [Projenin amacı](#1-projenin-amacı)
2. [Özellikler](#2-özellikler)
3. [Kullanılan teknolojiler](#3-kullanılan-teknolojiler)
4. [Yazılım mimarisi](#4-yazılım-mimarisi)
5. [Veri modeli](#5-veri-modeli)
6. [AJAX kullanımı](#6-ajax-kullanımı)
7. [SignalR ile gerçek zamanlı bildirimler](#7-signalr-ile-gerçek-zamanlı-bildirimler)
8. [Ekran görüntüleri](#8-ekran-görüntüleri)
9. [Sistem gereksinimleri](#9-sistem-gereksinimleri)
10. [Kurulum ve çalıştırma](#10-kurulum-ve-çalıştırma)
11. [Demo giriş bilgileri](#11-demo-giriş-bilgileri-yerel-eğitim-demosu)
12. [Roller ve yetkiler](#12-roller-ve-yetkiler)
13. [Güvenlik önlemleri](#13-güvenlik-önlemleri)
14. [Klasör yapısı](#14-klasör-yapısı)
15. [Sık karşılaşılan sorunlar](#15-sık-karşılaşılan-sorunlar)
16. [Bilinen sınırlamalar](#16-bilinen-sınırlamalar)
17. [Lisans ve içerik notu](#17-lisans-ve-içerik-notu)

---

## 1. Projenin amacı

Emlak Portalı, satılık ve kiralık konut, iş yeri ve arsa ilanlarının yayımlandığı bir web uygulamasıdır. Projenin amacı, ders yönergesinde istenen iki ayrı arayüzü tek bir ASP.NET Core MVC uygulamasında bir araya getirmektir:

- **Genel (kullanıcı) arayüzü:**
  - Ziyaretçiler ilanları kategori, tür, konum, fiyat, metrekare ve özelliklere göre filtreleyerek inceler.
  - Üye olan kullanıcılar ilanları favorilerine ekler, satın alma veya kiralama talebi gönderir ve yorum yazar.
- **Yönetici arayüzü:**
  - Yönetici; ilanları, fotoğrafları, kategorileri, talepleri, yorumları, iletişim mesajlarını, kullanıcıları ve rolleri bir yönetim panelinden yönetir.
  - Üyelerin yaptığı işlemler yönetim paneline **SignalR** ile sayfa yenilenmeden bildirilir.

Uygulama, ders kapsamında incelenen örnek projenin (CoreMVC-db-uygulama / uy01) mimarisini temel alır:
- Model – ViewModel – Controller – View katmanları
- GenericRepository
- AutoMapper
- Identity
- SignalR (`GeneralHub`)

Ara sınav (vize) projesinde kurulan ilan ve kategori yapısı bu mimariyle yeniden düzenlenmiş ve genişletilmiştir.

---

## 2. Özellikler

### Ziyaretçi ve üye arayüzü

| Özellik | Açıklama |
|---|---|
| Ana sayfa | Hızlı arama formu, veri tabanından hesaplanan sayılar, kategoriler, öne çıkan ve son eklenen ilanlar |
| İlan sayfaları | Satılık (`/satilik`), kiralık (`/kiralik`), tüm ilanlar (`/ilanlar`) ve kategori sayfaları (`/kategori/villa` vb.) |
| Gelişmiş filtre | Tür, kategori, şehir, ilçe, fiyat, metrekare, oda, banyo, bina yaşı, ısınma ve özellikler (balkon, bahçe, otopark, asansör, eşyalı, site içi, havuz); sıralama ve sayfalama. Tamamı **AJAX** ile, sayfa yenilenmeden çalışır |
| İlan detayı | Fotoğraf galerisi (küçük resimler, ok tuşları, tam ekran görünüm), ilan bilgileri, özellikler, konum bilgisi, onaylı yorumlar, talep formu, benzer ilanlar |
| Üyelik | Üye ol, oturum aç / kapat, profil güncelleme, parola değiştirme |
| Favoriler | Favorilere ekleme / çıkarma (AJAX) ve **Favorilerim** sayfası |
| Talepler | Satın alma veya kiralama talebi gönderme (AJAX). **Taleplerim** sayfasında durum takibi (Beklemede / Onaylandı / Reddedildi / İptal Edildi) ve bekleyen talebi iptal etme |
| Yorumlar | Üyeler yorum yazar; yorum, yönetici veya editör onayından sonra yayımlanır |
| İletişim | İletişim formu; mesaj yönetim paneline düşer |

### Yönetim paneli (`/Admin`)

| Bölüm | Açıklama |
|---|---|
| Genel bakış | Veri tabanından hesaplanan istatistik kartları, kategorilere göre ilan grafiği (Chart.js), son talepler, canlı bildirim akışı |
| İlanlar | Ekleme / düzenleme / silme, durum değiştirme (Aktif, Pasif, Satıldı, Kiralandı). Çoklu fotoğraf yükleme, kapak seçme, fotoğraf açıklaması ve sırası, fotoğraf silme |
| Kategoriler | Ekleme / düzenleme / silme (ilanı olan kategori silinemez) |
| Talepler | Onaylama / reddetme, üyeye not yazma, istenirse ilanı "Satıldı / Kiralandı" yapma |
| Yorumlar | Onaylama / reddetme / silme |
| Mesajlar | Okundu / okunmadı işaretleme, silme |
| Kullanıcılar | Ekleme / düzenleme / kilitleme / silme, rol atama |
| Roller | Rol ekleme / düzenleme / silme (sistem rolleri silinemez), yetki matrisi |
| Bildirimler | Bildirim zili ve bildirim listesi (SignalR ile anlık güncellenir) |

---

## 3. Kullanılan teknolojiler

| Alan | Teknoloji | Projedeki kullanımı |
|---|---|---|
| Çatı | ASP.NET Core MVC, **.NET 8.0 (LTS)**, C# | Bütün uygulama (`Program.cs`) |
| Veri tabanı | Microsoft SQL Server | `EmlakPortaliFinalDb` veri tabanı (`appsettings.json` → `sqlCon`) |
| ORM | Entity Framework Core 8 (Code First + Migration) | `Models/AppDbContext.cs`, 8 migration, `Models/SeedData.cs` başlangıç verisi |
| Veri erişimi | Generic Repository deseni | `Repositories/GenericRepository.cs` ve ondan türeyen 8 repository |
| Nesne eşleme | AutoMapper | `Mapping/MapProfile.cs` (Entity ↔ ViewModel) |
| Üyelik | ASP.NET Core Identity (`AppUser`, `AppRole`) | Kayıt, giriş, parola hash'leme, kilitleme, rol yönetimi |
| Oturum | Çerez (cookie) tabanlı kimlik doğrulama | `EmlakPortaliCookie` (HttpOnly, SameSite=Lax) |
| Yetkilendirme | Rol tabanlı (`[Authorize(Roles = …)]`) | Admin, Editor, Uye rolleri (`Models/AppRoles.cs`) |
| Gerçek zamanlı iletişim | ASP.NET Core SignalR | `Hubs/GeneralHub.cs`, adres `/general-hub` |
| İstemci | JavaScript, jQuery, **jQuery AJAX**, jQuery Validate (Türkçe mesajlar) | `wwwroot/js/*.js` |
| Arayüz | Razor, HTML, CSS, **Bootstrap 5**, **SB Admin 2 (Bootstrap 4)**, Font Awesome, Chart.js | `Views/Shared/_Layout.cshtml`, `_LayoutAdmin.cshtml` |
| Bildirim | AspNetCoreHero.ToastNotification (Notyf) | İşlem sonrası sağ altta çıkan bildirimler |

> Yönerge ".NET 7.0 ve üzeri" ister. .NET 7'nin desteği sona erdiği ve vize projesi de .NET 8 ile yazıldığı için proje **.NET 8.0 (LTS)** ile geliştirilmiştir. Mimari, örnek proje (CoreMVC-db-uygulama / uy01) ile aynıdır.

---

## 4. Yazılım mimarisi

Uygulama, MVC deseni üzerine kurulmuş katmanlı bir yapıya sahiptir. Bir isteğin izlediği yol aşağıdaki şemada gösterilmiştir:

```mermaid
flowchart LR
    T["Tarayıcı<br/>(Razor sayfası, jQuery)"] -->|HTTP / AJAX| C["Controller<br/>(Controllers/)"]
    C -->|ViewModel doğrulama| VM["ViewModel<br/>(ViewModels/)"]
    C -->|AutoMapper| M["MapProfile<br/>(Mapping/)"]
    C --> R["Repository<br/>(Repositories/)"]
    R --> DB[("SQL Server<br/>EF Core · AppDbContext")]
    C -->|View / PartialView / JSON| T
    C --> S["Servisler<br/>(Services/)"]
    S -->|IHubContext| H["GeneralHub<br/>(SignalR)"]
    H -. anlık mesaj .-> T
```

| Katman | Klasör | Görevi |
|---|---|---|
| **Model (Entity)** | `Models/` | Veri tabanı tablolarını temsil eden sınıflar. Ortak alanlar (`Id`, `IsActive`, `Created`, `Updated`) `BaseEntity` sınıfındadır. `AppDbContext`, `IdentityDbContext<AppUser, AppRole, string>` sınıfından türer. |
| **ViewModel** | `ViewModels/` | Formlar ve sayfalar için kullanılan modeller. Doğrulama kuralları (`[Required]`, `[StringLength]`, `[Range]`, `[Compare]`) ve Türkçe hata mesajları buradadır. AJAX cevapları ortak `ResultModel` (Status, Message, Data) ile döner. |
| **Repository** | `Repositories/` | `GenericRepository<T>` ortak CRUD işlemlerini (GetAll, GetById, Add, Update, Delete, Where, Any, Count) sağlar. `ListingRepository` gibi türetilmiş sınıflar tabloya özel sorguları (filtreli arama, benzer ilanlar) içerir. |
| **Mapping** | `Mapping/` | AutoMapper `MapProfile` ile Entity ↔ ViewModel dönüşümleri. Formdan değiştirilmemesi gereken alanlar (`Id`, `ListingNo`, `ViewCount`) eşlemede yok sayılır. |
| **Controller** | `Controllers/` | 14 controller. Kullanıcı tarafı: Home, Listing, Favorite, Request, Comment, Account. Yönetim tarafı: Admin, Property, Category, RequestAdmin, CommentAdmin, MessageAdmin, User, Role. |
| **View** | `Views/` | Razor sayfaları. Kullanıcı arayüzü `_Layout.cshtml`, yönetim paneli `_LayoutAdmin.cshtml` ile çizilir. İlan kartı (`_ListingCard`) ve filtre sonuçları (`_ListingResults`) ortak partial görünümlerdir. |
| **Servisler** | `Services/` | `DashboardService` (istatistikler), `AdminNotificationService` (bildirim kaydı + SignalR), `PhotoStorageService` (fotoğraf kaydetme), `AdminSeeder` (roller ve demo hesaplar), `AppClaimsFactory` (çereze ad soyad bilgisi). |
| **Hub** | `Hubs/` | SignalR `GeneralHub`: yöneticileri "Admins", editörleri "Editors" grubuna alır. |

Bütün repository ve servisler `Program.cs` içinde Dependency Injection ile kaydedilir (`AddScoped`). Controller'lar bunları kurucu metotlarında (constructor) alır. Veri tabanı işlemleri `async/await` ve LINQ ile yapılır.

---

## 5. Veri modeli

Tablolar Code First yaklaşımıyla C# sınıflarından oluşturulmuştur. İlişkiler ve kurallar `AppDbContext.OnModelCreating` içinde Fluent API ile tanımlanır.

```mermaid
erDiagram
    Category ||--o{ Listing : "içerir"
    Listing ||--o{ ListingPhoto : "fotoğrafları"
    AppUser ||--o{ Favorite : "ekler"
    Listing ||--o{ Favorite : "favorilenir"
    AppUser ||--o{ ListingRequest : "gönderir"
    Listing ||--o{ ListingRequest : "talep edilir"
    AppUser ||--o{ Comment : "yazar"
    Listing ||--o{ Comment : "yorumlanır"
    AppUser |o--o{ ContactMessage : "gönderebilir"
```

| Tablo | Açıklama | Önemli kurallar |
|---|---|---|
| `Categories` | İlan kategorileri (Villa, Daire, Ofis, Arsa …) | Ad ve kısa adres (slug) benzersizdir |
| `Listings` | İlanlar | `ListingNo` (EP…) benzersizdir; ilanı olan kategori silinemez (`Restrict`) |
| `ListingPhotos` | İlan fotoğrafları | İlan silinince fotoğrafları da silinir (`Cascade`) |
| `Favorites` | Üye – ilan favorileri | Aynı üye aynı ilanı bir kez favorileyebilir (benzersiz indeks) |
| `ListingRequests` | Satın alma / kiralama talepleri | Bir üyenin aynı ilan için yalnızca bir bekleyen talebi olabilir (filtreli benzersiz indeks) |
| `Comments` | İlan yorumları | Onay bekler / onaylandı / reddedildi durumları |
| `Notifications` | Yönetim paneli bildirimleri | SignalR ile gönderilen bildirimlerin kaydı |
| `ContactMessages` | İletişim formu mesajları | Gönderen üye silinirse mesaj kalır (`SetNull`) |
| `AspNetUsers`, `AspNetRoles` … | Identity tabloları | `AppUser` (ad soyad, şehir) ve `AppRole` (açıklama) alanlarıyla genişletilmiştir |

---

## 6. AJAX kullanımı

Projede sayfa yenilenmeden yapılan bütün işlemler **jQuery AJAX** (`$.ajax`) ile gerçekleştirilir.

| İşlem | İstemci kodu | Sunucu (Controller) | Cevap türü |
|---|---|---|---|
| İlan filtreleme, sıralama, sayfalama | `wwwroot/js/listing-filter.js` | `ListingController` (`Index`, `Satilik`, `Kiralik`, `Category`) | Partial HTML (`_ListingResults`) |
| Favori ekle / çıkar | `wwwroot/js/site.js` | `FavoriteController.Toggle` | JSON (`ResultModel`) |
| Talep gönderme, yorum yazma | `wwwroot/js/listing-detail.js` | `RequestController.Create`, `CommentController.Create` | JSON |
| Talep iptali, durum yenileme | `wwwroot/js/my-requests.js` | `RequestController.Cancel`, `MyStatuses` | JSON |
| İlan durumu değiştirme, fotoğraf işlemleri | `Views/Property/*.cshtml` | `PropertyController.ChangeStatus`, `SetCover`, `UpdatePhoto`, `DeletePhoto` | JSON |
| Yorum onaylama / silme | `Views/CommentAdmin/Index.cshtml` | `CommentAdminController.SetStatus`, `Delete` | JSON |
| Bildirim zili, istatistikler | `wwwroot/js/admin.js` | `AdminController.LatestNotifications`, `Stats`, `MarkAllRead` | JSON |

**Örnek akış – ilan filtreleme:**

1. Kullanıcı filtre panelinde bir seçim yapar (ör. *İlan türü: Kiralık*).
2. `listing-filter.js` form değerlerini toplar ve `X-Requested-With: XMLHttpRequest` başlığıyla GET isteği gönderir.
3. `ListingController` isteğin AJAX olduğunu bu başlıktan anlar. Sayfanın tamamı yerine yalnızca `_ListingResults` partial görünümünü döndürür.
4. Gelen HTML yalnızca sonuç alanına (`#listingResults`) yazılır.
5. Adres çubuğu `history.pushState` ile güncellenir (ör. `/ilanlar?Type=Kiralik`). Böylece filtrelenmiş sayfa paylaşılabilir; sayfa yeniden yüklenmez.

![AJAX ile ilan filtreleme](docs/screenshots/03-ilan-listesi-ajax-filtre.jpg)
*Şekil 1 – "Kiralık" seçildiğinde sonuçlar sayfa yenilenmeden güncellendi (4 ilan bulundu).*

**Güvenlik:** POST türündeki her AJAX isteğine antiforgery (CSRF) belirteci `RequestVerificationToken` başlığıyla otomatik eklenir (`site.js`, `admin.js` → `$.ajaxSetup`). Sunucuda `[ValidateAntiForgeryToken]` ile doğrulanır. Oturum gerektiren bir AJAX isteğinde giriş yapılmamışsa sunucu yönlendirme yerine `401` durum kodu döndürür; istemci kullanıcıyı giriş sayfasına yönlendirir.

---

## 7. SignalR ile gerçek zamanlı bildirimler

SignalR, sunucunun tarayıcıya, tarayıcı istemeden anlık mesaj göndermesini sağlar. Projede yönetim panelinin canlı tutulması ve üyelere talep durumunun bildirilmesi için kullanılır.

```mermaid
sequenceDiagram
    participant U as Üye (tarayıcı)
    participant RC as RequestController
    participant NS as AdminNotificationService
    participant DB as SQL Server
    participant H as GeneralHub
    participant A as Yönetici paneli (admin.js)
    U->>RC: Talebi Gönder (AJAX POST)
    RC->>DB: Talep kaydı
    RC->>NS: NotifyAsync(...)
    NS->>DB: Bildirim kaydı
    NS->>H: Clients.Group("Admins").SendAsync("onNotification", bildirim, istatistikler)
    H-->>A: onNotification
    A->>A: Sayaçlar, zil, menü rozetleri, grafik ve canlı akış güncellenir
```

| Olay | Kim alır | Paneldeki etkisi |
|---|---|---|
| `onNotification` | Yöneticiler (talep, yorum, iletişim mesajı, yeni üye); editörler yalnızca ilan ve yorum bildirimlerini alır | Toast bildirimi, zil sayacı, canlı akış satırı, istatistik kartları |
| `onStatsChanged` | Yöneticiler ve editörler | İlan, kategori, talep veya yorum durumu değişince sayaçlar ve grafik güncellenir |
| `onRequestStatusChanged` | Yalnızca talebin sahibi olan üye (`Clients.User`) | **Taleplerim** sayfasında talebin durumu ve yönetici notu anında değişir |

**Teknik ayrıntılar:**
- Hub (`Hubs/GeneralHub.cs`) `[Authorize]` ile korunur; yalnızca oturum açmış kullanıcılar bağlanabilir.
- Bağlanan kullanıcı rolüne göre "Admins" veya "Editors" grubuna alınır. Böylece bildirimler herkese (`Clients.All`) değil, yalnızca yetkili gruba gönderilir.
- Hub dışındaki sınıflardan mesaj göndermek için `IHubContext<GeneralHub>` kullanılır (`Services/AdminNotificationService.cs`).
- Bildirimler önce veri tabanına kaydedilir. Panel sonradan açılsa da zil listesinde görünür.
- İstemci (`wwwroot/js/admin.js`) bağlantı koparsa `withAutomaticReconnect()` ile yeniden bağlanır. Bağlantı durumu üst çubukta "Canlı bağlantı aktif" olarak gösterilir.

![SignalR canlı bildirim](docs/screenshots/13-signalr-canli-bildirim.png)
*Şekil 2 – Bir üye ilan sayfasından yorum gönderdiğinde yönetim panelinde sayfa yenilenmeden çıkan bildirimler: üstteki canlı bilgi şeridi, sağ alttaki bildirim, zil sayacı ve "Onay bekleyen yorum" kartı.*

---

## 8. Ekran görüntüleri

> **Görüntüler hakkında:**
> - Bu bölümdeki görüntüler uygulamanın çalışan hâlinden alınmıştır.
> - Gerçek veri tabanına dokunulmamak için görüntüler, temiz kurulumla oluşturulan **ayrı bir test veri tabanında** alınmıştır.
> - Görsellerde gerçek kişi bilgisi bulunmaması için bu test veri tabanında demo hesapların adları "Demo Yönetici", "Demo Editör" ve "Demo Üye" olarak gösterilmiştir.
> - Favori, talep, yorum ve iletişim mesajı kayıtları kurgusal örnek verilerdir.
> - E-posta adresleri `.test` uzantılı deneme adresleridir.

### 8.1 Kullanıcı arayüzü

#### Ana sayfa
Hızlı arama formu, veri tabanından hesaplanan sayılar ve kategoriler. Altında öne çıkan ilanlar yer alır.

![Ana sayfa – öne çıkan ilanlar](docs/screenshots/02-ana-sayfa-one-cikan-ilanlar.jpg)

#### İlan detayı ve fotoğraf galerisi
İlan başlığı, fiyatı, temsili konum bilgisi, fotoğraf galerisi (küçük resimler ve oklar), favori düğmesi ve satın alma / kiralama talep formu.

![İlan detayı](docs/screenshots/04-ilan-detay.jpg)

Galerideki büyük fotoğrafa tıklandığında fotoğraf tam ekran açılır ve oklarla gezilebilir.

![Fotoğraf galerisi](docs/screenshots/05-fotograf-galerisi.jpg)

İlan sayfasının alt bölümünde konum bilgisi, onaylanmış yorumlar ve yorum formu bulunur.

![İlan detayı – yorumlar](docs/screenshots/06-ilan-detay-yorumlar.png)

#### Üyelik
Üye ol formu; boş gönderildiğinde ViewModel'deki kurallara göre Türkçe doğrulama mesajları gösterilir. Oturum açma ekranında kullanıcı adı veya e-posta ile giriş yapılabilir.

| Üye ol (doğrulama mesajları) | Oturum aç |
|---|---|
| ![Üye ol](docs/screenshots/07-uye-ol-dogrulama.png) | ![Oturum aç](docs/screenshots/08-oturum-ac.png) |

#### Favorilerim ve Taleplerim
Üyenin favorilere eklediği ilanlar ve gönderdiği talepler. Taleplerim sayfasında talep durumu ve yönetici notu görünür; bekleyen talepler iptal edilebilir.

![Favorilerim](docs/screenshots/09-favorilerim.jpg)

![Taleplerim](docs/screenshots/10-taleplerim.png)

#### İletişim
İletişim formu. Mesajlar yalnızca veri tabanına kaydedilir ve yönetim panelindeki **Mesajlar** bölümünde görüntülenir.

![İletişim](docs/screenshots/11-iletisim.png)

#### Mobil görünüm
Bootstrap'in duyarlı (responsive) ızgara yapısı sayesinde sayfalar telefon ekranına uyum sağlar.

| Ana sayfa (mobil) | İlan detayı (mobil) |
|---|---|
| ![Mobil ana sayfa](docs/screenshots/25-mobil-ana-sayfa.png) | ![Mobil ilan detayı](docs/screenshots/26-mobil-ilan-detay.png) |

### 8.2 Yönetim paneli

#### Genel bakış
Bütün sayılar veri tabanındaki gerçek kayıtlardan hesaplanır ve SignalR ile güncellenir. Sol menüde bekleyen talep, yorum ve mesaj sayıları rozet olarak gösterilir.

![Yönetim paneli](docs/screenshots/12-yonetim-paneli.png)

#### İlan yönetimi
İlan listesi (durum değiştirme AJAX ile yapılır) ve ilan düzenleme sayfasındaki fotoğraf yönetimi. Fotoğraf yönetiminde kapak seçme, açıklama ve sıra güncelleme ile silme işlemleri sayfa yenilenmeden yapılır.

![İlan yönetimi](docs/screenshots/14-ilan-yonetimi.png)

![İlan düzenleme – fotoğraflar](docs/screenshots/15-ilan-duzenleme-fotograflar.jpg)

#### Kategori yönetimi

![Kategori yönetimi](docs/screenshots/16-kategori-yonetimi.png)

#### Talep yönetimi
Talepler listelenir. Talep detayında yönetici talebi onaylar veya reddeder, üyeye not yazar ve isterse ilanın durumunu da günceller. Kaydedilen durum üyenin Taleplerim sayfasına SignalR ile anında yansır.

![Talep yönetimi](docs/screenshots/17-talep-yonetimi.png)

![Talep detayı](docs/screenshots/18-talep-detayi.png)

#### Yorum yönetimi ve iletişim mesajları

![Yorum yönetimi](docs/screenshots/19-yorum-yonetimi.png)

![İletişim mesajları](docs/screenshots/20-iletisim-mesajlari.png)

#### Kullanıcı ve rol yönetimi
Kullanıcı ekleme, düzenleme, kilitleme, silme ve rol atama. Roller sayfasında sistem rolleri ve yetki matrisi gösterilir.

![Kullanıcı yönetimi](docs/screenshots/21-kullanici-yonetimi.png)

![Rol yönetimi](docs/screenshots/22-rol-yonetimi.png)

#### Rol tabanlı erişim
Editör rolündeki kullanıcı yönetim panelinde genel bakış ve bildirimlerin yanında yalnızca **İlanlar** ve **Yorumlar** yönetimini görür. Kategori, talep, mesaj, kullanıcı ve rol menüleri gösterilmez. Yetkisi olmayan bir adresi (ör. `/User`) doğrudan yazdığında erişim engellenir.

| Editör paneli | Yetkisiz erişim |
|---|---|
| ![Editör paneli](docs/screenshots/23-editor-paneli.png) | ![Yetkisiz erişim](docs/screenshots/24-yetkisiz-erisim.png) |

---

## 9. Sistem gereksinimleri

| Gereksinim | Açıklama |
|------------|----------|
| İşletim sistemi | Windows 10 / 11 |
| Visual Studio | **Visual Studio 2022 (17.8 veya üstü)**, "ASP.NET ve web geliştirme" iş yükü ile |
| .NET SDK | **.NET 8.0 SDK** (Visual Studio 2022 ile gelir). Kontrol: `dotnet --list-sdks` → 8.0.x görünmelidir |
| Veri tabanı | **SQL Server** (Express, Developer veya LocalDB). SQL Server Management Studio isteğe bağlıdır |
| Tarayıcı | Güncel Chrome, Edge veya Firefox |

---

## 10. Kurulum ve çalıştırma

### 10.1 Projeyi Visual Studio 2022 ile açın
1. Proje klasöründeki **`EmlakPortali.sln`** dosyasına çift tıklayın (veya Visual Studio → *File → Open → Project/Solution*).
2. Solution Explorer'da **EmlakPortali** projesinin görüntülendiğini kontrol edin.

### 10.2 Gerekli paketleri yükleyin
NuGet paketleri ilk derlemede (Build → Build Solution, `Ctrl+Shift+B`) otomatik indirilir. İndirilmezse Solution Explorer'da çözüme sağ tıklayıp **Restore NuGet Packages** seçin.

| Paket | Sürüm | Kullanım amacı |
|-------|-------|----------------|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.34 | SQL Server bağlantısı |
| Microsoft.EntityFrameworkCore.Design | 8.0.34 | Migration oluşturma (tasarım zamanı) |
| Microsoft.EntityFrameworkCore.Tools | 8.0.34 | Package Manager Console komutları (`Add-Migration`, `Update-Database`) |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.34 | Üyelik, rol ve oturum yönetimi |
| AutoMapper | 16.3.0 | Model ↔ ViewModel dönüşümleri |
| AspNetCoreHero.ToastNotification | 1.1.0 | Bildirim (toast) mesajları |

SignalR, .NET 8 ile birlikte geldiği için ayrı paket gerekmez.

### 10.3 SQL Server bağlantısını ayarlayın
`EmlakPortali/appsettings.json` dosyasındaki bağlantı cümlesi, varsayılan SQL Server örneğine ve Windows kimlik doğrulamasına göre yazılmıştır:

```json
"ConnectionStrings": {
  "sqlCon": "Server=(local);Database=EmlakPortaliFinalDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```

Bilgisayarınızdaki SQL Server adı farklıysa yalnızca `Server=` kısmını değiştirin:

| SQL Server türü | Server değeri |
|-----------------|---------------|
| Varsayılan örnek | `(local)` veya `.` |
| SQL Server Express | `.\SQLEXPRESS` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

### 10.4 Migration ve veri tabanının oluşturulması
Aşağıdaki iki yoldan birini kullanmanız yeterlidir:

- **Otomatik (varsayılan):** Uygulama ilk çalıştığında bekleyen migration'lar kendiliğinden uygulanır (`appsettings.json` → `"Database": { "AutoMigrate": true }`). Veri tabanı yoksa oluşturulur.
- **Elle:** *Tools → NuGet Package Manager → Package Manager Console* açın. *Default project* olarak **EmlakPortali** seçiliyken şu komutu çalıştırın:
  ```
  Update-Database
  ```

Kurulumda şunlar oluşur:
- Tüm tablolar (8 migration)
- **Admin, Editor ve Uye** rolleri
- **8 kategori**
- Her kategoride bir tane olmak üzere **8 kurgusal ilan** (4 satılık, 4 kiralık) ve bu ilanların **76 fotoğrafı**

Fotoğraf dosyaları `EmlakPortali/wwwroot/img/ilanlar/` klasöründedir. Rol, kategori, ilan ve fotoğraf kayıtları `Models/SeedData.cs` dosyasında tanımlıdır.

### 10.5 Projeyi çalıştırın
1. Visual Studio araç çubuğunda başlatma profili olarak **https** (veya **http**) seçin.
2. **F5** (hata ayıklamalı) ya da **Ctrl+F5** (hata ayıklamasız) tuşuna basın.
3. Tarayıcıda ana sayfa açılır:
   - http profili: `http://localhost:5137`
   - https profili: `https://localhost:7182`

Uygulama Visual Studio'dan **Development** ortamında çalışır (`Properties/launchSettings.json`). İlk açılışta aşağıdaki demo hesapları kendiliğinden oluşturulur.

---

## 11. Demo giriş bilgileri (yerel eğitim demosu)

| Rol | Ad Soyad | Kullanıcı adı | E-posta | Şifre |
|-----|----------|---------------|---------|-------|
| **Yönetici (Admin)** | Fatma Bozdemir | `yonetici` | yonetici@ornek-emlak.test | `Yenişifre3` |
| **Editör (Editor)** | Eda Duru | `Edaduruu` | editortest@ornek-emlak.test | `Yenişifre1` |
| **Üye (Uye)** | Uras Bozdemir | `Urasbzdmr` | uyetest@ornek-emlak.test | `Yenişifre2` |

**Giriş:**
- Giriş için sağ üstteki **Oturum Aç** bağlantısını kullanın; kullanıcı adı veya e-posta ile giriş yapılabilir.
- Yönetici ve editör girişten sonra yönetim paneline (`/Admin`), üye ana sayfaya yönlendirilir.
- **Üye Ol** sayfasından açılan yeni hesaplar otomatik olarak **Uye** rolü alır.

**Bu hesaplar hakkında:**
- Hesaplar **yalnızca Development ortamında** `Services/AdminSeeder.cs` tarafından, `Models/SeedData.cs` içindeki `DemoAccounts` listesinden oluşturulur. Production ortamında demo hesabı oluşturulmaz.
- Parolalar veri tabanına düz metin olarak değil, ASP.NET Identity'nin güvenli parola özetleme (PBKDF2 hash) mekanizmasıyla kaydedilir.
- Aynı kullanıcı adı veya e-posta zaten varsa hesap yeniden oluşturulmaz ve parolası değiştirilmez; hesaplar çoğalmaz.
- E-posta adresleri gerçek değildir (`.test` uzantısı deneme amaçlı ayrılmıştır).
- Şifreler yalnızca bu eğitim projesine özeldir; gerçek bir hesapta kullanılmamalıdır.
- Giriş bilgileri sitenin arayüzünde gösterilmez; yalnızca bu kılavuzda yer alır.

> **Development dışı ortamda ilk yönetici:** Uygulama Production ortamında çalıştırılırsa ve sistemde yönetici yoksa, ilk yönetici User Secrets veya ortam değişkenlerindeki şu ayarlardan oluşturulur: `AdminSetup:UserName`, `AdminSetup:Email`, `AdminSetup:Password`, `AdminSetup:FullName`.

---

## 12. Roller ve yetkiler

| İşlem | Ziyaretçi | Üye (Uye) | Editör (Editor) | Yönetici (Admin) |
|-------|:---------:|:---------:|:---------------:|:----------------:|
| İlanları görüntüleme, filtreleme, iletişim formu | ✔ | ✔ | ✔ | ✔ |
| Favoriler, talep gönderme, yorum yazma, Taleplerim | – | ✔ | ✔ | ✔ |
| Yönetim paneli genel bakış | – | – | ✔ (ilan ve yorum bilgileri) | ✔ |
| İlan ve fotoğraf yönetimi | – | – | ✔ | ✔ |
| Yorum onaylama / reddetme / silme | – | – | ✔ | ✔ |
| Kategori yönetimi | – | – | – | ✔ |
| Talep onaylama / reddetme | – | – | – | ✔ |
| İletişim mesajları | – | – | – | ✔ |
| Kullanıcı ve rol yönetimi | – | – | – | ✔ |

**Yetkilendirme nasıl çalışır?**
- Yetkiler controller sınıflarına eklenen `[Authorize(Roles = …)]` öznitelikleriyle tanımlanır. Örnekler:
  - `PropertyController`: Admin ve Editor girebilir.
  - `CategoryController`: yalnızca Admin girebilir.
- Menülerin gizlenmesine ek olarak, adres doğrudan yazıldığında da erişim engellenir:
  - Oturum açmamış kullanıcı giriş sayfasına yönlendirilir.
  - Yetkisi olmayan kullanıcı *"Bu sayfaya erişim yetkiniz yok"* sayfasına yönlendirilir.
- Yönetici bir kullanıcının rolünü değiştirdiğinde veya hesabını kilitlediğinde, o kullanıcının açık oturumu en geç 1 dakika içinde geçersiz olur.

---

## 13. Güvenlik önlemleri

| Önlem | Uygulama |
|---|---|
| Parola güvenliği | Identity parola hash'i (PBKDF2). En az 8 karakter; büyük harf, küçük harf ve rakam zorunlu |
| Hatalı giriş kilidi | 5 hatalı denemede hesap 3 dakika kilitlenir |
| CSRF koruması | Bütün POST işlemlerinde `[ValidateAntiForgeryToken]`; AJAX isteklerinde belirteç `RequestVerificationToken` başlığıyla gönderilir |
| Oturum değişikliği | Başka sekmede giriş veya çıkış yapıldıysa çıplak HTTP 400 hatası yerine Türkçe uyarı gösterilir, form tekrar gönderilebilir (`Filters/AntiforgeryRecoveryFilter.cs`) |
| Çerez | HttpOnly, SameSite=Lax; çıkış işlemi POST ile yapılır |
| Dosya yükleme | Fotoğraflarda uzantı, boyut ve sayı kontrolü |
| Veri doğrulama | ViewModel kuralları hem tarayıcıda (jQuery Validate) hem sunucuda (`ModelState`) kontrol edilir |
| Gizli bilgiler | Bağlantı cümlesinde parola yoktur (Windows kimlik doğrulaması) |

---

## 14. Klasör yapısı

```
05_Final_Projesi/
├─ EmlakPortali.sln
├─ README.md                          ← proje raporu, kurulum ve kullanım kılavuzu (bu dosya)
├─ TEKNIK_RAPOR.md                    ← ayrıntılı teknik rapor, sözlü sınav soruları, video planı
├─ FINAL_UYGUNLUK_RAPORU.md           ← yönerge ve örnek projeyle karşılaştırma
├─ TESLIM_ONCESI_TEKNIK_DENETIM.md    ← teslim öncesi teknik denetim raporu
├─ KOD_VE_ARAYUZ_KANIT_REHBERI.md     ← kod satırları ve arayüz kanıtları çalışma rehberi
├─ ILERLEME_DURUMU.md                 ← geliştirme ve test günlüğü
├─ docs/
│  └─ screenshots/                    ← README ekran görüntüleri
└─ EmlakPortali/
   ├─ Controllers/          ← kullanıcı ve yönetici controller'ları
   ├─ Models/               ← entity sınıfları, AppDbContext, SeedData, roller
   ├─ ViewModels/           ← formlarda ve sayfalarda kullanılan modeller
   ├─ Repositories/         ← GenericRepository ve ondan türeyen repository'ler
   ├─ Mapping/              ← AutoMapper MapProfile
   ├─ Services/             ← istatistik, bildirim (SignalR), fotoğraf kaydetme, başlangıç hesapları
   ├─ Hubs/                 ← SignalR GeneralHub
   ├─ Filters/              ← oturum değişikliğinde güvenlik doğrulaması uyarısı
   ├─ Localisation/         ← Türkçe Identity ve doğrulama mesajları
   ├─ ViewComponents/       ← kategori menüsü
   ├─ Views/                ← Razor sayfaları (_Layout: kullanıcı, _LayoutAdmin: SB Admin 2)
   ├─ Migrations/           ← EF Core migration dosyaları
   └─ wwwroot/              ← css, js, kütüphaneler, ilan fotoğrafları (img/ilanlar)
```

---

## 15. Sık karşılaşılan sorunlar

| Sorun | Çözüm |
|-------|-------|
| "A network-related or instance-specific error…" | `appsettings.json` içindeki `Server=` değerini kendi SQL Server adınıza göre değiştirin (bölüm 10.3). |
| Demo hesaplarıyla giriş yapılamıyor | Uygulamanın Development ortamında çalıştığını kontrol edin (Visual Studio profilleri bunu otomatik ayarlar). Çıktı penceresinde "Demo hesabı oluşturuldu" satırları görünmelidir. |
| 5 hatalı girişten sonra hesap kilitlendi | 3 dakika bekleyip tekrar deneyin. |
| Form gönderirken "güvenlik doğrulaması yenilendi" uyarısı | Başka bir sekmede giriş veya çıkış yapılmıştır. Sayfa yenilenmiştir; formu tekrar göndermeniz yeterlidir. |
| https sertifika uyarısı | Visual Studio ilk çalıştırmada geliştirme sertifikasına güvenmeyi sorar; *Evet* deyin veya **http** profilini kullanın. |
| SignalR bildirimini aynı tarayıcıda deneyemiyorum | Aynı tarayıcının sekmeleri aynı oturumu paylaşır. Yönetici ve üye için ayrı oturum gerekir: biri normal pencere, diğeri gizli pencere olabilir ya da iki farklı tarayıcı kullanılabilir. |

---

## 16. Bilinen sınırlamalar

- Gerçek e-posta, SMS veya WhatsApp gönderimi yoktur. Bildirimler yalnızca uygulama içinde (toast ve yönetim paneli) gösterilir.
- Harita servisi kullanılmamıştır; konum bilgileri temsilidir.
- Ödeme, sepet veya çevrimiçi sözleşme işlemleri yoktur. Talep yalnızca yöneticiye iletilen bir başvurudur.
- Kayıt olduktan sonra otomatik oturum açılmaz; kullanıcı giriş sayfasına yönlendirilir.
- AutoMapper 15 ve sonraki sürümleri lisans anahtarı ister. Anahtar tanımlı değilse uygulama günlüğüne bir uyarı yazılır, çalışma etkilenmez. Anahtar varsa kaynak koda değil, User Secrets'a (`AutoMapper:LicenseKey`) yazılmalıdır.

---

## 17. Lisans ve içerik notu

Bu proje eğitim amaçlıdır. İlan metinleri kurgusaldır; ilan görselleri yapay zekâ ile üretilmiştir. Gerçek kişi, telefon numarası veya e-posta adresi kullanılmamıştır.

Kullanılan açık kaynak kütüphaneler kendi lisanslarına tabidir: Bootstrap, SB Admin 2, jQuery, Font Awesome, Chart.js, AutoMapper, Notyf.
