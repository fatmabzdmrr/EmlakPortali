using EmlakPortali.Data;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public AdminUser? GetByUsername(string username)
        {
            return _context.AdminUsers
                .FirstOrDefault(a => a.Username == username);
        }

        public void Add(AdminUser admin)
        {
            _context.AdminUsers.Add(admin);
            _context.SaveChanges();
        }
    }
}