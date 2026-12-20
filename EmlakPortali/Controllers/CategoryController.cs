using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.Services;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.Controllers
{
    // Kategori yönetimi (hocanın CategoryController yapısı; yetkilendirme ve silme koruması eklendi).
    // Yalnızca Admin (Editör bu sayfalara erişemez).
    [Authorize(Roles = AppRoles.Admin)]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly AdminNotificationService _adminNotifier;

        public CategoryController(CategoryRepository categoryRepository, IMapper mapper, INotyfService notify, AdminNotificationService adminNotifier)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notify = notify;
            _adminNotifier = adminNotifier;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetOrderedAsync(onlyActive: false);
            var models = _mapper.Map<List<CategoryModel>>(categories);
            var counts = await _categoryRepository.GetListingCountsAsync();
            foreach (var m in models) m.ListingCount = counts.TryGetValue(m.Id, out var c) ? c : 0;
            return View(models);
        }

        public IActionResult Add() => View(new CategoryModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var slug = string.IsNullOrWhiteSpace(model.Slug) ? EnumHelper.ToSlug(model.Name) : model.Slug;
            if (await _categoryRepository.AnyAsync(c => c.Name == model.Name.Trim()))
            {
                ModelState.AddModelError(nameof(model.Name), "Girilen kategori adı kayıtlıdır!");
                return View(model);
            }
            if (await _categoryRepository.AnyAsync(c => c.Slug == slug))
            {
                ModelState.AddModelError(nameof(model.Slug), "Bu URL adı başka bir kategoride kullanılıyor!");
                return View(model);
            }

            var category = _mapper.Map<Category>(model);
            category.Name = model.Name.Trim();
            category.Slug = slug;
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);

            await _adminNotifier.PushStatsAsync($"Kategori eklendi: {category.Name}");
            _notify.Success("Kategori eklendi.");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null) return NotFound();

            var slug = string.IsNullOrWhiteSpace(model.Slug) ? EnumHelper.ToSlug(model.Name) : model.Slug;
            if (await _categoryRepository.AnyAsync(c => c.Name == model.Name.Trim() && c.Id != model.Id))
            {
                ModelState.AddModelError(nameof(model.Name), "Girilen kategori adı kayıtlıdır!");
                return View(model);
            }
            if (await _categoryRepository.AnyAsync(c => c.Slug == slug && c.Id != model.Id))
            {
                ModelState.AddModelError(nameof(model.Slug), "Bu URL adı başka bir kategoride kullanılıyor!");
                return View(model);
            }

            _mapper.Map(model, category); // AutoMapper: ViewModel -> mevcut entity
            category.Name = model.Name.Trim();
            category.Slug = slug;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            await _adminNotifier.PushStatsAsync($"Kategori güncellendi: {category.Name}");
            _notify.Success("Kategori güncellendi.");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            var model = _mapper.Map<CategoryModel>(category);
            model.ListingCount = await _categoryRepository.CountListingsAsync(id);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Kategoriye bağlı ilan varsa silinmez (veri tabanında da DeleteBehavior.Restrict tanımlıdır).
            if (await _categoryRepository.HasListingsAsync(id))
            {
                _notify.Error("Bu kategoriye bağlı ilanlar olduğu için silinemez! Önce ilanları başka kategoriye taşıyınız veya kategoriyi pasif yapınız.");
                return RedirectToAction(nameof(Index));
            }
            await _categoryRepository.DeleteAsync(id);
            await _adminNotifier.PushStatsAsync("Kategori silindi.");
            _notify.Success("Kategori silindi.");
            return RedirectToAction(nameof(Index));
        }
    }
}
