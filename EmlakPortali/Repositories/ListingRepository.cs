using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class ListingRepository : GenericRepository<Listing>
    {
        public ListingRepository(AppDbContext context) : base(context)
        {
        }

        // İlan + kategori + fotoğraflar (detay ve düzenleme sayfaları)
        public async Task<Listing?> GetDetailAsync(int id)
        {
            return await _context.Listings
                .Include(l => l.Category)
                .Include(l => l.Photos.OrderBy(p => p.DisplayOrder))
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        // Liste sayfalarında kullanılan temel sorgu (kategori + kapak fotoğrafı)
        public IQueryable<Listing> QueryWithCover()
        {
            return _context.Listings
                .AsNoTracking()
                .Include(l => l.Category)
                .Include(l => l.Photos); // kapak fotoğrafı ve karttaki fotoğraf sayısı için (yalnızca kapak alınırsa sayı hep 1 görünür)
        }

        // Gelişmiş filtreleme (LINQ ile koşullar adım adım eklenir). Parametre Models katmanındaki ListingQuery sınıfıdır.
        public async Task<(List<Listing> Items, int Total)> SearchAsync(ListingQuery f, bool onlyActive = true)
        {
            var q = QueryWithCover();

            if (onlyActive) q = q.Where(l => l.Status == ListingStatus.Aktif);
            else if (f.Status.HasValue) q = q.Where(l => l.Status == f.Status.Value);

            if (!string.IsNullOrWhiteSpace(f.Keyword))
            {
                var k = f.Keyword.Trim();
                q = q.Where(l => l.Title.Contains(k) || l.Description.Contains(k) || l.Neighborhood.Contains(k) || l.ListingNo == k);
            }
            if (f.Type.HasValue) q = q.Where(l => l.ListingType == f.Type.Value);
            if (f.CategoryId.HasValue) q = q.Where(l => l.CategoryId == f.CategoryId.Value);
            if (!string.IsNullOrWhiteSpace(f.City)) q = q.Where(l => l.City == f.City);
            if (!string.IsNullOrWhiteSpace(f.District)) q = q.Where(l => l.District.Contains(f.District.Trim()));
            if (f.MinPrice.HasValue) q = q.Where(l => l.Price >= f.MinPrice.Value);
            if (f.MaxPrice.HasValue) q = q.Where(l => l.Price <= f.MaxPrice.Value);
            if (f.MinArea.HasValue) q = q.Where(l => l.GrossArea >= f.MinArea.Value);
            if (f.MaxArea.HasValue) q = q.Where(l => l.GrossArea <= f.MaxArea.Value);
            if (!string.IsNullOrWhiteSpace(f.RoomCount))
            {
                if (f.RoomCount == "5+") q = q.Where(l => l.RoomCount != null && (l.RoomCount.StartsWith("5") || l.RoomCount.StartsWith("6") || l.RoomCount.StartsWith("7")));
                else q = q.Where(l => l.RoomCount == f.RoomCount);
            }
            if (f.MinBathroom.HasValue) q = q.Where(l => l.BathroomCount >= f.MinBathroom.Value);
            if (f.MaxBuildingAge.HasValue) q = q.Where(l => l.BuildingAge != null && l.BuildingAge <= f.MaxBuildingAge.Value);
            if (!string.IsNullOrWhiteSpace(f.HeatingType)) q = q.Where(l => l.HeatingType == f.HeatingType);
            if (f.HasBalcony) q = q.Where(l => l.HasBalcony);
            if (f.HasGarden) q = q.Where(l => l.HasGarden);
            if (f.HasParking) q = q.Where(l => l.HasParking);
            if (f.HasElevator) q = q.Where(l => l.HasElevator);
            if (f.IsFurnished) q = q.Where(l => l.IsFurnished);
            if (f.InComplex) q = q.Where(l => l.InComplex);
            if (f.HasPool) q = q.Where(l => l.HasPool);

            q = f.Sort switch
            {
                "fiyat-artan" => q.OrderBy(l => l.Price),
                "fiyat-azalan" => q.OrderByDescending(l => l.Price),
                "m2-azalan" => q.OrderByDescending(l => l.GrossArea),
                "eski" => q.OrderBy(l => l.Created),
                _ => q.OrderByDescending(l => l.Created)
            };

            var total = await q.CountAsync();
            if (f.Page < 1) f.Page = 1;
            var items = await q.Skip((f.Page - 1) * f.PageSize).Take(f.PageSize).ToListAsync();
            return (items, total);
        }

        public async Task<List<Listing>> GetFeaturedAsync(int count)
        {
            return await QueryWithCover()
                .Where(l => l.Status == ListingStatus.Aktif && l.IsFeatured)
                .OrderByDescending(l => l.Created).Take(count).ToListAsync();
        }

        public async Task<List<Listing>> GetLatestAsync(int count)
        {
            return await QueryWithCover()
                .Where(l => l.Status == ListingStatus.Aktif)
                .OrderByDescending(l => l.Created).Take(count).ToListAsync();
        }

        public async Task<List<Listing>> GetSimilarAsync(Listing listing, int count)
        {
            return await QueryWithCover()
                .Where(l => l.Id != listing.Id && l.Status == ListingStatus.Aktif &&
                            (l.CategoryId == listing.CategoryId || l.City == listing.City))
                .OrderByDescending(l => l.CategoryId == listing.CategoryId)
                .ThenByDescending(l => l.Created)
                .Take(count).ToListAsync();
        }

        public async Task<List<string>> GetCitiesAsync()
        {
            return await _context.Listings.Where(l => l.Status == ListingStatus.Aktif)
                .Select(l => l.City).Distinct().OrderBy(c => c).ToListAsync();
        }

        public async Task<string> GenerateListingNoAsync()
        {
            var last = await _context.Listings.OrderByDescending(l => l.ListingNo).Select(l => l.ListingNo).FirstOrDefaultAsync();
            var number = 100001;
            if (last != null && last.Length > 2 && int.TryParse(last[2..], out var n)) number = n + 1;
            return "EP" + number;
        }

        public async Task IncreaseViewCountAsync(int id)
        {
            await _context.Listings.Where(l => l.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(l => l.ViewCount, l => l.ViewCount + 1));
        }
    }
}
