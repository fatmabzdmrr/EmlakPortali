using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public interface IAdminRepository
    {
        AdminUser? GetByUsername(string username);
        void Add(AdminUser admin);
    }
}
