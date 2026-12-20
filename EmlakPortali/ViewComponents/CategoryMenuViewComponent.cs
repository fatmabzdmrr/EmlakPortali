using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmlakPortali.ViewComponents
{
    // Menüdeki ve altbilgideki kategori bağlantılarını veri tabanından üretir.
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryMenuViewComponent(CategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(string mode = "dropdown")
        {
            var categories = await _categoryRepository.GetOrderedAsync(onlyActive: true);
            return View(mode == "footer" ? "Footer" : "Default", categories);
        }
    }
}
