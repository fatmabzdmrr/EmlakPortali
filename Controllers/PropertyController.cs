using EmlakPortali.Models;
using EmlakPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmlakPortali.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace EmlakPortali.Controllers
{
    public class PropertyController : Controller
    {
        private readonly IPropertyRepository _repository;
        private readonly ICategoryRepository _categoryRepository;

        public PropertyController(
            IPropertyRepository repository,
            ICategoryRepository categoryRepository)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public IActionResult Index(PropertySearchViewModel model)
        {
            model.Properties = _repository.Search(
                model.Keyword,
                model.CategoryId,
                model.City,
                model.District,
                model.ListingType,
                model.MinPrice,
                model.MaxPrice);

            model.Categories = _categoryRepository.GetAll();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_PropertyList", model);
            }

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(
                _categoryRepository.GetAll(), "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Property property)
        {
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _repository.Add(property);
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(
                _categoryRepository.GetAll(), "Id", "Name");

            return View(property);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var property = _repository.GetById(id);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var property = _repository.GetById(id);

            if (property == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                _categoryRepository.GetAll(),
                "Id", "Name", property.CategoryId);

            return View(property);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, Property property)
        {
            if (id != property.Id)
            {
                return BadRequest();
            }

            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                _repository.Update(property);
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(
                _categoryRepository.GetAll(),
                "Id", "Name", property.CategoryId);

            return View(property);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var property = _repository.GetById(id);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);

            return RedirectToAction("Index");
        }
    }
}