using BulkyWeb.Models;

namespace BulkyWeb.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAll();
        Task<Category?> GetById(int id);
        Task<Category> Create(Category category);
        Task<Category?> Update(int id, Category category);
        Task<Category?> DeleteById(int id);
    }
}
