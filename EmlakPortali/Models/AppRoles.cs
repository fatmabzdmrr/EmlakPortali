namespace EmlakPortali.Models
{
    // Sistem rollerinin adları tek yerde tutulur; [Authorize(Roles = ...)] özniteliklerinde ve menülerde kullanılır.
    //   Admin  : yönetim panelinin tamamı (kategori, talep, mesaj, kullanıcı ve rol yönetimi dahil)
    //   Editor : yalnızca ilan yönetimi ve yorum onayı (yönetim panelinin sınırlı bölümü)
    //   Uye    : sitede favori, satın alma/kiralama talebi ve yorum
    // Yönetim panelinden eklenen diğer rollere kod içinde yetki bağlanmadığı için ek erişim vermezler.
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Editor = "Editor";
        public const string Uye = "Uye";

        // Yönetim paneline girebilen roller (Admin ve Editör)
        public const string Panel = Admin + "," + Editor;

        public static readonly string[] System = { Admin, Editor, Uye };

        public static bool IsSystem(string? roleName) => roleName != null && System.Contains(roleName);

        public static string DisplayName(string role) => role switch
        {
            Admin => "Yönetici",
            Editor => "Editör",
            Uye => "Üye",
            _ => role
        };
    }
}
