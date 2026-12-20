# Emlak Portalı – ASP.NET Core MVC Final Projesi

Akdeniz Üniversitesi · Bilgisayar Programcılığı · İnternet Programcılığı I dersi final projesi (Konu 5: Emlak Portalı).

## Projenin amacı

Emlak Portalı; satılık ve kiralık konut, iş yeri ve arsa ilanlarının listelendiği, ziyaretçilerin ilanları
filtreleyerek inceleyebildiği, üyelerin ilanları favorilerine ekleyip satın alma / kiralama talebi gönderebildiği
ve yorum yazabildiği bir web uygulamasıdır. Yönetici; ilanları, kategorileri, fotoğrafları, kullanıcıları, rolleri,
talepleri, yorumları ve iletişim mesajlarını yönetim panelinden yönetir. Yeni talep, yorum ve mesajlar yönetim
paneline SignalR ile sayfa yenilenmeden bildirilir.

> **Eğitim amaçlı proje:** Bu uygulama yalnızca ders kapsamında hazırlanmıştır, gerçek bir emlak hizmeti değildir.
> Sitedeki **ilanlar, fiyatlar ve adresler kurgusaldır**; ilan **fotoğraflarının tamamı yapay zekâ ile üretilmiştir**
> ve gerçek bir mülkü göstermez. Sitede ödeme veya sepet yoktur; "talep" yalnızca yöneticiye iletilen bir başvurudur.
> Gerçek e-posta, SMS veya WhatsApp gönderimi yapılmaz; iletişim formu mesajları yalnızca veri tabanına kaydedilir.

---

## Kullanılan teknolojiler

| Alan | Teknoloji |
|------|-----------|
| Çatı | ASP.NET Core MVC, **.NET 8.0 (LTS)**, C# |
| Veri tabanı | Microsoft SQL Server, Entity Framework Core 8 (Code First + Migration) |
| Mimari | Model – ViewModel – View – Controller, GenericRepository + türetilmiş repository'ler, Dependency Injection, async/await, LINQ |
| Nesne eşleme | AutoMapper (`Mapping/MapProfile.cs`) |
| Üyelik ve güvenlik | ASP.NET Core Identity (AppUser, AppRole), çerez (cookie) tabanlı oturum, rol tabanlı yetkilendirme, Antiforgery (CSRF) koruması |
| Arayüz | Razor, HTML, CSS, Bootstrap 5 (kullanıcı arayüzü), SB Admin 2 / Bootstrap 4 (yönetim paneli), Font Awesome, Chart.js |
| İstemci | JavaScript, jQuery, jQuery AJAX, jQuery Validate (Türkçe mesajlar) |
| Gerçek zamanlı | SignalR (`Hubs/GeneralHub.cs`, adres: `/general-hub`) |
| Bildirim | AspNetCoreHero.ToastNotification (Notyf) |

> Yönerge ".NET 7.0 ve üzeri" ister. .NET 7'nin desteği sona erdiği ve vize projesi de .NET 8 ile yazıldığı için
> proje **.NET 8.0 (LTS)** ile geliştirilmiştir. Mimari, hocanın örnek projesi (CoreMVC-db-uygulama / uy01) ile aynıdır.

---

## Özellikler

**Ziyaretçi ve üye arayüzü**
- Ana sayfa: hızlı arama, öne çıkan ilanlar, istatistikler, kategoriler
- Satılık (`/satilik`), kiralık (`/kiralik`), tüm ilanlar (`/ilanlar`) ve kategori sayfaları (`/kategori/villa` vb.)
- Sayfa yenilenmeden **AJAX ile filtreleme** (tür, kategori, şehir, fiyat, metrekare, oda, özellikler, sıralama)
- İlan detayı: fotoğraf galerisi, ilan bilgileri, özellikler, onaylı yorumlar, talep formu
- Üye ol, oturum aç / kapat, profil ve parola değiştirme
- Favorilere ekleme / çıkarma (AJAX)
- Satın alma ve kiralama talebi gönderme; **Taleplerim** sayfasında durumun (Beklemede / Onaylandı / Reddedildi) takibi
- Yorum yazma (yönetici veya editör onayından sonra yayımlanır)
- İletişim formu (mesaj yönetim paneline düşer)

**Yönetim paneli** (`/Admin`)
- Genel bakış: veri tabanından hesaplanan istatistikler, kategori grafiği, canlı bildirimler (SignalR)
- İlanlar: ekle / düzenle / sil / durum değiştir, çoklu fotoğraf yükleme, kapak seçme, fotoğraf silme
- Kategoriler: ekle / düzenle / sil (ilanı olan kategori silinemez)
- Talepler: onayla / reddet, yönetici notu, ilanı satıldı / kiralandı yapma
- Yorumlar: onayla / reddet / sil
- Mesajlar: okundu / okunmadı işaretleme, silme
- Kullanıcılar: ekle / düzenle / kilitle / sil, rol atama
- Roller ve yetkiler, bildirimler

---

## Sistem gereksinimleri

| Gereksinim | Açıklama |
|------------|----------|
| İşletim sistemi | Windows 10 / 11 |
| Visual Studio | **Visual Studio 2022 (17.8 veya üstü)**, "ASP.NET ve web geliştirme" iş yükü ile |
| .NET SDK | **.NET 8.0 SDK** (Visual Studio 2022 ile gelir). Kontrol: `dotnet --list-sdks` → 8.0.x görünmelidir |
| Veri tabanı | **SQL Server** (Express, Developer veya LocalDB). SQL Server Management Studio isteğe bağlıdır |
| Tarayıcı | Güncel Chrome, Edge veya Firefox |

---

## Kurulum ve çalıştırma

### 1. Projeyi Visual Studio 2022 ile açın
1. Proje klasöründeki **`EmlakPortali.sln`** dosyasına çift tıklayın (veya Visual Studio → *File → Open → Project/Solution*).
2. Solution Explorer'da **EmlakPortali** projesinin görüntülendiğini kontrol edin.

### 2. Gerekli paketleri yükleyin
NuGet paketleri ilk derlemede (Build → Build Solution, `Ctrl+Shift+B`) otomatik indirilir.
İndirilmezse Solution Explorer'da çözüme sağ tıklayıp **Restore NuGet Packages** seçin.

| Paket | Sürüm | Kullanım amacı |
|-------|-------|----------------|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.34 | SQL Server bağlantısı |
| Microsoft.EntityFrameworkCore.Design | 8.0.34 | Migration oluşturma (tasarım zamanı) |
| Microsoft.EntityFrameworkCore.Tools | 8.0.34 | Package Manager Console komutları (`Add-Migration`, `Update-Database`) |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.34 | Üyelik, rol ve oturum yönetimi |
| AutoMapper | 16.3.0 | Model ↔ ViewModel dönüşümleri |
| AspNetCoreHero.ToastNotification | 1.1.0 | Bildirim (toast) mesajları |

SignalR, .NET 8 ile birlikte geldiği için ayrı paket gerekmez.

### 3. SQL Server bağlantısını ayarlayın
`EmlakPortali/appsettings.json` dosyasındaki bağlantı cümlesi varsayılan SQL Server örneğine ve Windows kimlik doğrulamasına göre yazılmıştır:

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

### 4. Migration ve veri tabanının oluşturulması
Aşağıdaki iki yoldan birini kullanmanız yeterlidir:

- **Otomatik (varsayılan):** Uygulama ilk çalıştığında bekleyen migration'lar kendiliğinden uygulanır
  (`appsettings.json` → `"Database": { "AutoMigrate": true }`). Veri tabanı yoksa oluşturulur.
- **Elle:** *Tools → NuGet Package Manager → Package Manager Console* açın, *Default project* olarak **EmlakPortali** seçiliyken:
  ```
  Update-Database
  ```

Kurulumda şunlar oluşur:
- Tüm tablolar (8 migration),
- **Admin, Editor ve Uye** rolleri,
- **8 kategori**,
- Her kategoride bir tane olmak üzere **8 kurgusal ilan** (4 satılık, 4 kiralık) ve bu ilanların **76 fotoğrafı**.

Fotoğraf dosyaları `EmlakPortali/wwwroot/img/ilanlar/` klasöründedir. Rol, kategori, ilan ve fotoğraf kayıtları `Models/SeedData.cs` dosyasında tanımlıdır.

### 5. Projeyi çalıştırın
Visual Studio araç çubuğunda başlatma profili olarak **https** (veya **http**) seçiliyken **F5** (hata ayıklamalı) ya da **Ctrl+F5** (hata ayıklamasız) tuşuna basın.
Tarayıcıda ana sayfa açılır (http profili: `http://localhost:5137`, https profili: `https://localhost:7182`).

Uygulama Visual Studio'dan **Development** ortamında çalışır (`Properties/launchSettings.json`). İlk açılışta aşağıdaki demo hesapları kendiliğinden oluşturulur.

---

## Demo giriş bilgileri (yerel eğitim demosu)

| Rol | Ad Soyad | Kullanıcı adı | E-posta | Şifre |
|-----|----------|---------------|---------|-------|
| **Yönetici (Admin)** | Fatma Bozdemir | `yonetici` | yonetici@ornek-emlak.test | `Yenişifre3` |
| **Editör (Editor)** | Eda Duru | `Edaduruu` | editortest@ornek-emlak.test | `Yenişifre1` |
| **Üye (Uye)** | Uras Bozdemir | `Urasbzdmr` | uyetest@ornek-emlak.test | `Yenişifre2` |

- Giriş için sağ üstteki **Oturum Aç** bağlantısını kullanın; kullanıcı adı veya e-posta ile giriş yapılabilir.
- Yönetici ve editör girişten sonra yönetim paneline (`/Admin`), üye ana sayfaya yönlendirilir.
- **Üye Ol** sayfasından açılan yeni hesaplar otomatik olarak **Uye** rolü alır.

Bu hesaplar hakkında:
- Hesaplar **yalnızca Development ortamında** `Services/AdminSeeder.cs` tarafından, `Models/SeedData.cs` içindeki
  `DemoAccounts` listesinden oluşturulur. Production ortamında demo hesabı oluşturulmaz.
- Parolalar veri tabanına düz metin olarak değil, ASP.NET Identity'nin güvenli parola özetleme (PBKDF2 hash) mekanizmasıyla kaydedilir.
- Aynı kullanıcı adı veya e-posta zaten varsa hesap yeniden oluşturulmaz ve parolası değiştirilmez; hesaplar çoğalmaz.
- E-posta adresleri gerçek değildir (`.test` uzantısı deneme amaçlı ayrılmıştır).
- Şifreler yalnızca bu eğitim projesine özeldir; gerçek bir hesapta kullanılmamalıdır.
- Giriş bilgileri sitenin arayüzünde gösterilmez; yalnızca bu kılavuzda yer alır.

> **Development dışı ortamda ilk yönetici:** Uygulama Production ortamında çalıştırılırsa ve sistemde yönetici yoksa,
> ilk yönetici User Secrets veya ortam değişkenlerindeki `AdminSetup:UserName`, `AdminSetup:Email`,
> `AdminSetup:Password` ve `AdminSetup:FullName` ayarlarından oluşturulur.

---

## Roller ve yetkiler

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

Yetkisiz bir adres açılmaya çalışıldığında oturum açmamış kullanıcı giriş sayfasına, yetkisi olmayan kullanıcı
*Erişim Engellendi* sayfasına yönlendirilir. Yönetici bir kullanıcının rolünü değiştirdiğinde veya hesabını
kilitlediğinde, o kullanıcının açık oturumu en geç 1 dakika içinde geçersiz olur.

---

## Klasör yapısı

```
05_Final_Projesi/
├─ EmlakPortali.sln
├─ README.md                ← kurulum ve kullanım kılavuzu (bu dosya)
├─ TEKNIK_RAPOR.md          ← ayrıntılı teknik rapor, sözlü sınav soruları, video planı
├─ FINAL_UYGUNLUK_RAPORU.md ← yönerge ve hocanın projesiyle karşılaştırma
├─ ILERLEME_DURUMU.md       ← geliştirme ve test günlüğü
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

## Sık karşılaşılan sorunlar

| Sorun | Çözüm |
|-------|-------|
| "A network-related or instance-specific error…" | `appsettings.json` içindeki `Server=` değerini kendi SQL Server adınıza göre değiştirin (3. adım). |
| Demo hesaplarıyla giriş yapılamıyor | Uygulamanın Development ortamında çalıştığını kontrol edin (Visual Studio profilleri bunu otomatik ayarlar). Çıktı penceresinde "Demo hesabı oluşturuldu" satırları görünmelidir. |
| 5 hatalı girişten sonra hesap kilitlendi | 3 dakika bekleyip tekrar deneyin. |
| Form gönderirken "güvenlik doğrulaması yenilendi" uyarısı | Başka bir sekmede giriş veya çıkış yapılmıştır. Sayfa yenilenmiştir; formu tekrar göndermeniz yeterlidir. |
| https sertifika uyarısı | Visual Studio ilk çalıştırmada geliştirme sertifikasına güvenmeyi sorar; *Evet* deyin veya **http** profilini kullanın. |

---

## Lisans ve içerik notu

Bu proje eğitim amaçlıdır. İlan metinleri kurgusaldır; ilan görselleri yapay zekâ ile üretilmiştir.
Gerçek kişi, telefon numarası veya e-posta adresi kullanılmamıştır.
