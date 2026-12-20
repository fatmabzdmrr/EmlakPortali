namespace EmlakPortali.Services
{
    // Yönetici tarafından yüklenen ilan fotoğraflarını doğrular ve wwwroot/uploads/ilanlar altına kaydeder.
    public class PhotoStorageService
    {
        public const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        public const int MaxFilesPerListing = 30;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private readonly IWebHostEnvironment _env;

        public PhotoStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        // Dosya uzantısı, boyutu ve dosya imzası (ilk baytlar) kontrol edilir. Hata yoksa null döner.
        public string? Validate(IFormFile file)
        {
            if (file == null || file.Length == 0) return "Boş dosya yüklenemez!";
            if (file.Length > MaxFileSize) return $"{file.FileName}: dosya boyutu 5 MB'ı geçemez!";
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) return $"{file.FileName}: yalnızca JPG, PNG veya WEBP yükleyebilirsiniz!";

            using var s = file.OpenReadStream();
            var header = new byte[12];
            var read = s.Read(header, 0, header.Length);
            bool ok = read >= 4 && (
                (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) ||                       // JPG
                (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47) ||  // PNG
                (read >= 12 && header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                 header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)); // WEBP
            return ok ? null : $"{file.FileName}: dosya içeriği geçerli bir resim değil!";
        }

        // Benzersiz (GUID) dosya adıyla kaydeder ve wwwroot'a göre göreli yolu döndürür.
        public async Task<string> SaveAsync(int listingId, IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "ilanlar", listingId.ToString());
            Directory.CreateDirectory(folder);
            var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
            await using var fs = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            await file.CopyToAsync(fs);
            return $"uploads/ilanlar/{listingId}/{fileName}";
        }

        // Yalnızca yönetici yüklemeleri (uploads klasörü) fiziksel olarak silinir; örnek ilan görselleri korunur.
        public void Delete(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("uploads/")) return;
            var full = Path.GetFullPath(Path.Combine(_env.WebRootPath, relativePath));
            var root = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
            if (full.StartsWith(root) && File.Exists(full)) File.Delete(full);
        }

        // İlan silindiğinde, içi boşalan wwwroot/uploads/ilanlar/{id} klasörü de kaldırılır.
        public void DeleteListingFolderIfEmpty(int listingId)
        {
            var folder = Path.Combine(_env.WebRootPath, "uploads", "ilanlar", listingId.ToString());
            if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                Directory.Delete(folder);
        }
    }
}
