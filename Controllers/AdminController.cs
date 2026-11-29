using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EmlakPortali.Repositories;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly ICategoryRepository _categoryRepository;

        public AdminController(
            IPropertyRepository propertyRepository,
            ICategoryRepository categoryRepository)
        {
            _propertyRepository = propertyRepository;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.PropertyCount = _propertyRepository.GetAll().Count();
            ViewBag.CategoryCount = _categoryRepository.GetAll().Count();

            return View();
        }
    }
}