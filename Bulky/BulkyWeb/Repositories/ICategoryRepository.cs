using BulkyWeb.Models;

namespace BulkyWeb.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAll();
    }
}
