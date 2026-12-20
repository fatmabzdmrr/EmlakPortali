using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmlakPortali.Controllers
{
    // Yönetici ilan yönetimi (vize projesindeki PropertyController'ın yeniden yazılmış hâli):
    // ilan ekleme / düzenleme / silme, durum güncelleme ve çoklu fotoğraf yönetimi.
    // Admin ve Editör erişebilir (Editör: ilan ve yorum yönetimi).
    [Authorize(Roles = AppRoles.Panel)]
    public class PropertyController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly ListingPhotoRepository _photoRepository;
        private readonly ListingRequestRepository _requestRepository;
        private readonly PhotoStorageService _photoStorage;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly AdminNotificationService _adminNotifier;

        public PropertyController(ListingRepository listingRepository, CategoryRepository categoryRepository, ListingPhotoRepository photoRepository,
            ListingRequestRepository requestRepository, PhotoStorageService photoStorage, IMapper mapper, INotyfService notify, AdminNotificationService adminNotifier)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _photoRepository = photoRepository;
            _requestRepository = requestRepository;
            _photoStorage = photoStorage;
            _mapper = mapper;
            _notify = notify;
            _adminNotifier = adminNotifier;
        }

        public async Task<IActionResult> Index(ListingFilterModel filter)
        {
            filter.PageSize = 20;
            var (items, total) = await _listingRepository.SearchAsync(filter.ToQuery(), onlyActive: false);
            filter.Items = _mapper.Map<List<ListingModel>>(items);
            filter.Total = total;
            filter.Categories = _mapper.Map<List<CategoryModel>>(await _categoryRepository.GetOrderedAsync(false));
            return View(filter);
        }

        public async Task<IActionResult> Add()
        {
            await FillCategoriesAsync();
            return View(new ListingModel { Status = ListingStatus.Aktif });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(160 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 160 * 1024 * 1024)]
        public async Task<IActionResult> Add(ListingModel model)
        {
            await ValidateCategoryFieldsAsync(model);
            ValidateFiles(model.PhotoFiles, 0);
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                return View(model);
            }

            var listing = _mapper.Map<Listing>(model); // AutoMapper: ListingModel -> Listing
            listing.ListingNo = await _listingRepository.GenerateListingNoAsync();
            listing.IsActive = listing.Status == ListingStatus.Aktif;
            listing.Created = DateTime.Now;
            listing.Updated = DateTime.Now;
            await _listingRepository.AddAsync(listing);

            var saved = await SavePhotosAsync(listing.Id, model.PhotoFiles);

            await _adminNotifier.PushStatsAsync($"Yeni ilan eklendi: {listing.ListingNo}");
            _notify.Success($"İlan eklendi ({listing.ListingNo}). {saved} fotoğraf yüklendi.");
            return RedirectToAction(nameof(Update), new { id = listing.Id });
        }

        public async Task<IActionResult> Update(int id)
        {
            var listing = await _listingRepository.GetDetailAsync(id);
            if (listing == null) return NotFound();
            await FillCategoriesAsync();
            return View(_mapper.Map<ListingModel>(listing));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(160 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 160 * 1024 * 1024)]
        public async Task<IActionResult> Update(ListingModel model)
        {
            var listing = await _listingRepository.GetDetailAsync(model.Id);
            if (listing == null) return NotFound();

            await ValidateCategoryFieldsAsync(model);
            ValidateFiles(model.PhotoFiles, listing.Photos.Count);
            if (!ModelState.IsValid)
            {
                await FillCategoriesAsync();
                model.Photos = _mapper.Map<List<ListingPhotoModel>>(listing.Photos.OrderBy(p => p.DisplayOrder));
                model.ListingNo = listing.ListingNo;
                return View(model);
            }

            var oldStatus = listing.Status;
            _mapper.Map(model, listing); // AutoMapper: formdaki değerler mevcut entity'ye aktarılır
            listing.IsActive = listing.Status == ListingStatus.Aktif;
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);

            var saved = await SavePhotosAsync(listing.Id, model.PhotoFiles);

            await _adminNotifier.PushStatsAsync(oldStatus != listing.Status ? $"{listing.ListingNo} durumu: {listing.Status.GetDisplayName()}" : null);
            _notify.Success("İlan güncellendi." + (saved > 0 ? $" {saved} yeni fotoğraf eklendi." : ""));
            return RedirectToAction(nameof(Update), new { id = listing.Id });
        }

        public async Task<IActionResult> Delete(int id)
        {
            var listing = await _listingRepository.GetDetailAsync(id);
            if (listing == null) return NotFound();
            ViewBag.RequestCount = await _requestRepository.CountAsync(r => r.ListingId == id);
            return View(_mapper.Map<ListingModel>(listing));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var listing = await _listingRepository.GetDetailAsync(id);
            if (listing == null) return NotFound();

            // Talep geçmişi olan ilan silinmez (DeleteBehavior.Restrict); durumu Pasif yapılmalıdır.
            if (await _requestRepository.AnyAsync(r => r.ListingId == id))
            {
                _notify.Error("Bu ilana ait talepler bulunduğu için silinemez. İlanın durumunu 'Pasif' yapabilirsiniz.");
                return RedirectToAction(nameof(Index));
            }

            var files = listing.Photos.Select(p => p.FilePath).ToList();
            await _listingRepository.DeleteAsync(id); // fotoğraf, favori ve yorum kayıtları cascade ile silinir
            foreach (var f in files) _photoStorage.Delete(f);
            _photoStorage.DeleteListingFolderIfEmpty(id);

            await _adminNotifier.PushStatsAsync($"İlan silindi: {listing.ListingNo}");
            _notify.Success("İlan silindi.");
            return RedirectToAction(nameof(Index));
        }

        // İlan listesinde hızlı durum değiştirme (jQuery AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, ListingStatus status)
        {
            if (!Enum.IsDefined(typeof(ListingStatus), status))
                return Json(new ResultModel { Status = false, Message = "Geçersiz durum!" });
            var listing = await _listingRepository.GetByIdAsync(id);
            if (listing == null) return Json(new ResultModel { Status = false, Message = "İlan bulunamadı!" });

            listing.Status = status;
            listing.IsActive = status == ListingStatus.Aktif;
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);
            await _adminNotifier.PushStatsAsync($"{listing.ListingNo} durumu: {status.GetDisplayName()}");
            return Json(new ResultModel { Status = true, Message = $"{listing.ListingNo} durumu '{status.GetDisplayName()}' olarak güncellendi." });
        }

        // ---------- Fotoğraf yönetimi (jQuery AJAX) ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetCover(int id)
        {
            var photo = await _photoRepository.GetByIdAsync(id);
            if (photo == null) return Json(new ResultModel { Status = false, Message = "Fotoğraf bulunamadı!" });
            await _photoRepository.SetCoverAsync(photo.ListingId, photo.Id);
            return Json(new ResultModel { Status = true, Message = "Kapak fotoğrafı güncellendi." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var photo = await _photoRepository.GetByIdAsync(id);
            if (photo == null) return Json(new ResultModel { Status = false, Message = "Fotoğraf bulunamadı!" });

            var listingId = photo.ListingId;
            var wasCover = photo.IsCover;
            var path = photo.FilePath;
            await _photoRepository.DeleteAsync(id);
            _photoStorage.Delete(path);

            int? newCoverId = null;
            if (wasCover)
            {
                // Kapak silindiyse sıradaki ilk fotoğraf kapak yapılır.
                var first = (await _photoRepository.GetByListingAsync(listingId)).FirstOrDefault();
                if (first != null)
                {
                    await _photoRepository.SetCoverAsync(listingId, first.Id);
                    newCoverId = first.Id;
                }
            }
            return Json(new ResultModel { Status = true, Message = "Fotoğraf silindi.", Data = new { newCoverId } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePhoto(int id, string? caption, int displayOrder)
        {
            var photo = await _photoRepository.GetByIdAsync(id);
            if (photo == null) return Json(new ResultModel { Status = false, Message = "Fotoğraf bulunamadı!" });
            if (caption?.Length > 100) return Json(new ResultModel { Status = false, Message = "Açıklama en fazla 100 karakter olmalıdır!" });
            photo.Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim();
            photo.DisplayOrder = Math.Clamp(displayOrder, 0, 999);
            photo.Updated = DateTime.Now;
            await _photoRepository.UpdateAsync(photo);
            return Json(new ResultModel { Status = true, Message = "Fotoğraf bilgisi güncellendi." });
        }

        // ---------- Yardımcı metotlar ----------
        private async Task FillCategoriesAsync()
        {
            var categories = await _categoryRepository.GetOrderedAsync(false);
            ViewBag.Categories = categories.Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() }).ToList();
            ViewBag.CategoryKinds = categories.ToDictionary(c => c.Id, c => (int)c.Kind);
        }

        // Kategori türüne göre zorunlu alanlar: konut için oda sayısı, banyo ve bina yaşı zorunludur.
        private async Task ValidateCategoryFieldsAsync(ListingModel model)
        {
            if (!model.CategoryId.HasValue) return;
            var category = await _categoryRepository.GetByIdAsync(model.CategoryId.Value);
            if (category == null)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Geçerli bir kategori seçiniz!");
                return;
            }
            if (category.Kind == PropertyKind.Konut)
            {
                if (string.IsNullOrWhiteSpace(model.RoomCount)) ModelState.AddModelError(nameof(model.RoomCount), "Konut ilanlarında oda sayısı zorunludur!");
                if (!model.BathroomCount.HasValue) ModelState.AddModelError(nameof(model.BathroomCount), "Konut ilanlarında banyo sayısı zorunludur!");
                if (!model.BuildingAge.HasValue) ModelState.AddModelError(nameof(model.BuildingAge), "Konut ilanlarında bina yaşı zorunludur!");
            }
            if (category.Kind == PropertyKind.Arsa)
            {
                // Arsa ilanında yapı bilgileri anlamsızdır; temizlenir.
                model.RoomCount = null; model.BathroomCount = null; model.BuildingAge = null; model.FloorInfo = null;
                model.TotalFloors = null; model.HeatingType = null; model.NetArea = null;
                model.HasBalcony = model.HasElevator = model.IsFurnished = model.HasPool = false;
                if (string.IsNullOrWhiteSpace(model.ZoningStatus)) ModelState.AddModelError(nameof(model.ZoningStatus), "Arsa ilanlarında imar durumu zorunludur!");
            }
            if (model.NetArea.HasValue && model.GrossArea.HasValue && model.NetArea > model.GrossArea)
                ModelState.AddModelError(nameof(model.NetArea), "Net metrekare brüt metrekareden büyük olamaz!");
        }

        private void ValidateFiles(List<IFormFile>? files, int existingCount)
        {
            if (files == null || files.Count == 0) return;
            if (existingCount + files.Count > PhotoStorageService.MaxFilesPerListing)
                ModelState.AddModelError(nameof(ListingModel.PhotoFiles), $"Bir ilana en fazla {PhotoStorageService.MaxFilesPerListing} fotoğraf eklenebilir!");
            foreach (var f in files)
            {
                var err = _photoStorage.Validate(f);
                if (err != null) ModelState.AddModelError(nameof(ListingModel.PhotoFiles), err);
            }
        }

        private async Task<int> SavePhotosAsync(int listingId, List<IFormFile>? files)
        {
            if (files == null || files.Count == 0) return 0;
            var order = await _photoRepository.GetNextOrderAsync(listingId);
            var hasCover = await _photoRepository.AnyAsync(p => p.ListingId == listingId && p.IsCover);
            var count = 0;
            foreach (var file in files)
            {
                var path = await _photoStorage.SaveAsync(listingId, file);
                await _photoRepository.AddAsync(new ListingPhoto
                {
                    ListingId = listingId,
                    FilePath = path,
                    DisplayOrder = order++,
                    IsCover = !hasCover && count == 0 // ilk yüklenen fotoğraf, kapak yoksa kapak olur
                });
                count++;
            }
            return count;
        }
    }
}
