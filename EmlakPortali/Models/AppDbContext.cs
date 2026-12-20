using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    // Hocanın projesindeki gibi IdentityDbContext<AppUser, AppRole, string> kullanılır:
    // Identity tabloları (AspNetUsers, AspNetRoles, AspNetUserRoles...) ile uygulama tabloları aynı veri tabanındadır.
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<ListingPhoto> ListingPhotos { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<ListingRequest> ListingRequests { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        // Kayıt tarihleri tek bir yerde atanır: yeni eklenen kayıtta Created/Updated,
        // güncellenen kayıtta Updated doldurulur. Böylece AutoMapper ile ViewModel'den gelen
        // boş (01.01.0001) tarih değerleri veri tabanına yazılamaz.
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetAuditDates();
            return base.SaveChangesAsync(cancellationToken);
        }

        public override int SaveChanges()
        {
            SetAuditDates();
            return base.SaveChanges();
        }

        private void SetAuditDates()
        {
            var now = DateTime.Now;
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity.Created == default) entry.Entity.Created = now;
                    entry.Entity.Updated = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(e => e.Created).IsModified = false; // oluşturulma tarihi değişmez
                    entry.Entity.Updated = now;
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- AppUser ----------
            modelBuilder.Entity<AppUser>(e =>
            {
                e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
                e.Property(u => u.City).HasMaxLength(50);
            });

            modelBuilder.Entity<AppRole>(e =>
            {
                e.Property(r => r.Description).HasMaxLength(200);
            });

            // ---------- Category ----------
            modelBuilder.Entity<Category>(e =>
            {
                e.Property(c => c.Name).HasMaxLength(50).IsRequired();
                e.Property(c => c.Slug).HasMaxLength(60).IsRequired();
                e.Property(c => c.Description).HasMaxLength(300);
                e.Property(c => c.Icon).HasMaxLength(40).IsRequired();
                e.HasIndex(c => c.Name).IsUnique();
                e.HasIndex(c => c.Slug).IsUnique();
            });

            // ---------- Listing ----------
            modelBuilder.Entity<Listing>(e =>
            {
                e.Property(l => l.ListingNo).HasMaxLength(12).IsRequired();
                e.Property(l => l.Title).HasMaxLength(150).IsRequired();
                e.Property(l => l.Description).IsRequired();
                e.Property(l => l.Price).HasPrecision(18, 2);
                e.Property(l => l.Dues).HasPrecision(18, 2);
                e.Property(l => l.Deposit).HasPrecision(18, 2);
                e.Property(l => l.City).HasMaxLength(50).IsRequired();
                e.Property(l => l.District).HasMaxLength(50).IsRequired();
                e.Property(l => l.Neighborhood).HasMaxLength(100).IsRequired();
                e.Property(l => l.Address).HasMaxLength(250);
                e.Property(l => l.NearbyPlaces).HasMaxLength(500);
                e.Property(l => l.RoomCount).HasMaxLength(10);
                e.Property(l => l.FloorInfo).HasMaxLength(30);
                e.Property(l => l.HeatingType).HasMaxLength(50);
                e.Property(l => l.DeedStatus).HasMaxLength(50);
                e.Property(l => l.ZoningStatus).HasMaxLength(100);

                e.HasIndex(l => l.ListingNo).IsUnique();
                e.HasIndex(l => new { l.Status, l.ListingType });
                e.HasIndex(l => l.City);
                e.HasIndex(l => l.Price);

                // Kategoriye bağlı ilan varken kategori silinemez (Restrict).
                e.HasOne(l => l.Category)
                 .WithMany(c => c.Listings)
                 .HasForeignKey(l => l.CategoryId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- ListingPhoto ----------
            modelBuilder.Entity<ListingPhoto>(e =>
            {
                e.Property(p => p.FilePath).HasMaxLength(300).IsRequired();
                e.Property(p => p.Caption).HasMaxLength(100);
                e.Property(p => p.Credit).HasMaxLength(300);
                e.HasIndex(p => new { p.ListingId, p.DisplayOrder });

                // İlan silinince fotoğraf kayıtları da silinir.
                e.HasOne(p => p.Listing)
                 .WithMany(l => l.Photos)
                 .HasForeignKey(p => p.ListingId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Favorite (AppUser <-> Listing çoktan çoğa) ----------
            modelBuilder.Entity<Favorite>(e =>
            {
                // Aynı kullanıcı aynı ilanı yalnızca bir kez favorileyebilir.
                e.HasIndex(f => new { f.AppUserId, f.ListingId }).IsUnique();

                e.HasOne(f => f.AppUser)
                 .WithMany(u => u.Favorites)
                 .HasForeignKey(f => f.AppUserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(f => f.Listing)
                 .WithMany(l => l.Favorites)
                 .HasForeignKey(f => f.ListingId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- ListingRequest ----------
            modelBuilder.Entity<ListingRequest>(e =>
            {
                e.Property(r => r.Message).HasMaxLength(1000).IsRequired();
                e.Property(r => r.Phone).HasMaxLength(20);
                e.Property(r => r.AdminNote).HasMaxLength(500);
                e.HasIndex(r => r.Status);

                // Bir kullanıcının aynı ilan için aynı anda yalnızca bir "Beklemede" talebi olabilir.
                e.HasIndex(r => new { r.AppUserId, r.ListingId })
                 .IsUnique()
                 .HasFilter("[Status] = 1");

                e.HasOne(r => r.AppUser)
                 .WithMany(u => u.Requests)
                 .HasForeignKey(r => r.AppUserId)
                 .OnDelete(DeleteBehavior.Cascade);

                // Talep geçmişi olan ilan silinemez; yönetici ilanı Pasif yapmalıdır.
                e.HasOne(r => r.Listing)
                 .WithMany(l => l.Requests)
                 .HasForeignKey(r => r.ListingId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Comment ----------
            modelBuilder.Entity<Comment>(e =>
            {
                e.Property(c => c.Content).HasMaxLength(1000).IsRequired();
                e.HasIndex(c => new { c.ListingId, c.Status });

                e.HasOne(c => c.AppUser)
                 .WithMany(u => u.Comments)
                 .HasForeignKey(c => c.AppUserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(c => c.Listing)
                 .WithMany(l => l.Comments)
                 .HasForeignKey(c => c.ListingId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Notification ----------
            modelBuilder.Entity<Notification>(e =>
            {
                e.Property(n => n.Title).HasMaxLength(100).IsRequired();
                e.Property(n => n.Message).HasMaxLength(300).IsRequired();
                e.Property(n => n.Url).HasMaxLength(200);
                e.Property(n => n.Icon).HasMaxLength(40);
                e.Property(n => n.Color).HasMaxLength(20);
                e.HasIndex(n => n.IsRead);
            });

            // ---------- ContactMessage (iletişim formu) ----------
            modelBuilder.Entity<ContactMessage>(e =>
            {
                e.Property(m => m.FirstName).HasMaxLength(50).IsRequired();
                e.Property(m => m.LastName).HasMaxLength(50).IsRequired();
                e.Property(m => m.Email).HasMaxLength(100).IsRequired();
                e.Property(m => m.Subject).HasMaxLength(120).IsRequired();
                e.Property(m => m.Message).HasMaxLength(2000).IsRequired();
                e.HasIndex(m => m.IsRead);
                // Üye silinirse mesaj kaybolmaz; yalnızca üye bağlantısı boşaltılır.
                e.HasOne(m => m.AppUser).WithMany()
                 .HasForeignKey(m => m.AppUserId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // Başlangıç verileri (roller ve kategoriler).
            // Hocanın projesindeki modelBuilder.Seed() uzantı metodu yaklaşımı.
            modelBuilder.Seed();
        }
    }
}
