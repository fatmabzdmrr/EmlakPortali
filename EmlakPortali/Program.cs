using System.Reflection;
using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using EmlakPortali.Filters;
using EmlakPortali.Hubs;
using EmlakPortali.Localisation;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- MVC + Antiforgery (AJAX isteklerinde token başlıktan okunur) ----------
// Doğrulama ve model bağlama mesajları Türkçe (Localisation/TurkishValidationMetadataProvider.cs).
builder.Services.AddControllersWithViews(options =>
{
    TurkishValidationMetadataProvider.SetTurkishBindingMessages(options);
    options.ModelMetadataDetailsProviders.Add(new TurkishValidationMetadataProvider());
    // Antiforgery doğrulaması başarısız olursa (ör. başka sekmede oturum değişti) çıplak 400 yerine Türkçe uyarı verilir.
    // Doğrulama kaldırılmaz; reddedilen istek yine işlenmez (Filters/AntiforgeryRecoveryFilter.cs).
    options.Filters.Add<AntiforgeryRecoveryFilter>();
});
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");

// ---------- Veri tabanı (SQL Server + EF Core, Code First) ----------
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));
});

// ---------- Repository'ler (Dependency Injection) ----------
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<ListingRepository>();
builder.Services.AddScoped<ListingPhotoRepository>();
builder.Services.AddScoped<FavoriteRepository>();
builder.Services.AddScoped<ListingRequestRepository>();
builder.Services.AddScoped<CommentRepository>();
builder.Services.AddScoped<NotificationRepository>();
builder.Services.AddScoped<ContactMessageRepository>();

// ---------- Uygulama servisleri ----------
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<AdminNotificationService>();
builder.Services.AddScoped<PhotoStorageService>();

// ---------- AutoMapper (MapProfile bu assembly içinden bulunur) ----------
builder.Services.AddAutoMapper(cfg =>
{
    // AutoMapper 15+ sürümleri lisans anahtarı ister; anahtar yoksa yalnızca uyarı yazar ve çalışmaya devam eder.
    // Anahtar varsa kaynak koda değil User Secrets'a "AutoMapper:LicenseKey" olarak yazılmalıdır.
    var key = builder.Configuration["AutoMapper:LicenseKey"];
    if (!string.IsNullOrWhiteSpace(key)) cfg.LicenseKey = key;
}, Assembly.GetExecutingAssembly());

// ---------- Toast bildirimleri (Notyf) ----------
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 6;
    config.IsDismissable = true;
    config.Position = NotyfPosition.BottomRight;
});

// ---------- ASP.NET Core Identity ----------
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddDefaultTokenProviders()
.AddErrorDescriber<ErrorDescription>()
.AddClaimsPrincipalFactory<AppClaimsFactory>()
.AddEntityFrameworkStores<AppDbContext>();

// ---------- Cookie tabanlı oturum ----------
// Yönetici bir üyeyi kilitlediğinde, parolasını veya rolünü değiştirdiğinde güvenlik damgası yenilenir.
// Çerez her 1 dakikada bir bu damgayla karşılaştırılır; uyuşmazsa üyenin oturumu kapanır (varsayılan 30 dakikadır).
builder.Services.Configure<SecurityStampValidatorOptions>(opt => opt.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.ConfigureApplicationCookie(opt =>
{
    opt.Cookie.Name = "EmlakPortaliCookie";
    opt.Cookie.HttpOnly = true;
    opt.Cookie.SameSite = SameSiteMode.Lax;
    opt.LoginPath = new PathString("/Account/Login");
    opt.LogoutPath = new PathString("/Account/Logout");
    opt.AccessDeniedPath = new PathString("/Account/AccessDenied");
    opt.ExpireTimeSpan = TimeSpan.FromDays(7);
    opt.SlidingExpiration = true;
    // AJAX isteklerinde giriş sayfasına yönlendirmek yerine 401/403 durum kodu döndürülür.
    opt.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Headers["X-Requested-With"] == "XMLHttpRequest") ctx.Response.StatusCode = 401;
        else ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    opt.Events.OnRedirectToAccessDenied = ctx =>
    {
        if (ctx.Request.Headers["X-Requested-With"] == "XMLHttpRequest") ctx.Response.StatusCode = 403;
        else ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
});

// ---------- SignalR ----------
builder.Services.AddSignalR();

var app = builder.Build();

// ---------- Veri tabanı kurulumu ve ilk yönetici ----------
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        if (app.Configuration.GetValue("Database:AutoMigrate", true))
        {
            // Bekleyen migration'ları uygular; veri tabanı yoksa oluşturur (yalnızca sqlCon'daki veri tabanı).
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        }
        // Roller + (yalnızca Development ortamında) SeedData.DemoAccounts demo hesapları.
        await AdminSeeder.EnsureAdminAsync(scope.ServiceProvider, app.Configuration, logger, app.Environment.IsDevelopment());
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Veri tabanı hazırlanırken hata oluştu. Bağlantı cümlesini (appsettings.json -> ConnectionStrings:sqlCon) kontrol ediniz.");
    }
}

// ---------- HTTP istek hattı ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Kimlik doğrulama (Identity çerezi) ve yetkilendirme ara katmanları.
// Not: .NET 7 ve sonrasında WebApplication, kimlik doğrulama servisleri kayıtlıysa UseAuthentication()'ı
// kendiliğinden ekler; hocanın projesi bu yüzden bu satır olmadan da çalışır. Burada sıra açıkça görülsün diye yazılmıştır.
app.UseAuthentication();
app.UseAuthorization();
app.UseNotyf();

// Okunabilir (SEO dostu) adresler
app.MapControllerRoute("ilanlar", "ilanlar", new { controller = "Listing", action = "Index" });
app.MapControllerRoute("satilik", "satilik", new { controller = "Listing", action = "Satilik" });
app.MapControllerRoute("kiralik", "kiralik", new { controller = "Listing", action = "Kiralik" });
app.MapControllerRoute("kategori", "kategori/{slug}", new { controller = "Listing", action = "Category" });
app.MapControllerRoute("ilan", "ilan/{id:int}/{slug?}", new { controller = "Listing", action = "Detail" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<GeneralHub>("/general-hub");

app.Run();
