using Microsoft.AspNetCore.Mvc;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _repository;

        public CategoryController(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var categories = _repository.GetAll();
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(category);
                return RedirectToAction("Index");
            }

            return View(category);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _repository.GetById(id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _repository.Update(category);
                return RedirectToAction("Index");
            }

            return View(category);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _repository.GetById(id);

            if (category == null)
            {
                return NotFound();
            }

            ViewBag.HasProperties =
                _repository.HasProperties(id);

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_repository.HasProperties(id))
            {
                TempData["Error"] =
                    "Bu kategoriye bağlı ilanlar olduğu için silinemez.";

                return RedirectToAction("Index");
            }

            _repository.Delete(id);

            return RedirectToAction("Index");
        }
    }
}