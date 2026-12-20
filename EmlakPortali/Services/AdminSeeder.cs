using EmlakPortali.Models;
using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Services
{
    // Uygulama açılışında rolleri ve başlangıç hesaplarını hazırlar (Program.cs içinden çağrılır).
    //
    // 1) Development ortamı (Visual Studio ile çalıştırma, launchSettings.json):
    //    Models/SeedData.cs -> DemoAccounts dizisindeki yönetici, editör ve üye hesapları oluşturulur.
    //    Parolalar UserManager.CreateAsync ile Identity'nin PasswordHasher'ından geçirilir (veri tabanına özet yazılır).
    //    Aynı kullanıcı adı veya e-posta zaten varsa hesap yeniden oluşturulmaz ve parolasına dokunulmaz;
    //    böylece hesaplar çoğalmaz ve yönetim panelinden yapılan değişiklikler korunur.
    //
    // 2) Development dışı ortam (Production): demo hesapları oluşturulmaz. Sistemde hiç Admin yoksa ilk yönetici
    //    User Secrets veya ortam değişkenlerindeki AdminSetup:UserName / Email / Password / FullName ayarlarından oluşturulur.
    public static class AdminSeeder
    {
        public static async Task EnsureAdminAsync(IServiceProvider services, IConfiguration config, ILogger logger, bool isDevelopment)
        {
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var roleManager = services.GetRequiredService<RoleManager<AppRole>>();

            foreach (var role in AppRoles.System)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new AppRole { Name = role });
            }

            if (isDevelopment)
                await EnsureDemoAccountsAsync(userManager, logger);

            var admins = await userManager.GetUsersInRoleAsync(AppRoles.Admin);
            if (admins.Count > 0) return;

            var userName = config["AdminSetup:UserName"];
            var email = config["AdminSetup:Email"];
            var password = config["AdminSetup:Password"];
            var fullName = config["AdminSetup:FullName"] ?? "Site Yöneticisi";

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Yönetici hesabı bulunamadı. Development ortamında demo hesapları kendiliğinden oluşturulur; diğer ortamlarda AdminSetup ayarlarını User Secrets veya ortam değişkenleriyle veriniz (README.md).");
                return;
            }

            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser { UserName = userName, Email = email, FullName = fullName, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    logger.LogError("Yönetici oluşturulamadı: {Errors}", string.Join(" ", result.Errors.Select(e => e.Description)));
                    return;
                }
            }
            await userManager.AddToRoleAsync(user, AppRoles.Admin);
            logger.LogInformation("Yönetici hesabı oluşturuldu: {UserName}", userName);
        }

        // Yalnızca Development ortamında çağrılır. Eksik olan demo hesabını oluşturur; var olana dokunmaz.
        private static async Task EnsureDemoAccountsAsync(UserManager<AppUser> userManager, ILogger logger)
        {
            foreach (var demo in SeedData.DemoAccounts)
            {
                // Kullanıcı adı veya e-posta kullanılıyorsa hesap zaten vardır (çift kayıt oluşmaz).
                if (await userManager.FindByNameAsync(demo.UserName) != null || await userManager.FindByEmailAsync(demo.Email) != null)
                    continue;

                var user = new AppUser { UserName = demo.UserName, Email = demo.Email, FullName = demo.FullName, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, demo.Password);
                if (!result.Succeeded)
                {
                    logger.LogError("Demo hesabı oluşturulamadı ({UserName}): {Errors}", demo.UserName, string.Join(" ", result.Errors.Select(e => e.Description)));
                    continue;
                }
                await userManager.AddToRoleAsync(user, demo.Role);
                logger.LogInformation("Demo hesabı oluşturuldu: {UserName} ({Role})", demo.UserName, demo.Role);
            }
        }
    }
}
