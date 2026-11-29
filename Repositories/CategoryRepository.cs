using EmlakPortali.Data;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Category> GetAll()
        {
            return _context.Categories.ToList();
        }

        public Category? GetById(int id)
        {
            return _context.Categories.Find(id);
        }

        public void Add(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public bool HasProperties(int id)
        {
            return _context.Properties
                .Any(p => p.CategoryId == id);
        }

        public void Delete(int id)
        {
            var category = _context.Categories.Find(id);

            if (category != null && !HasProperties(id))
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
    }
}