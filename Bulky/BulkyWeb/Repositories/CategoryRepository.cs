using BulkyWeb.Data;
using BulkyWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkyWeb.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext;
        }

        public ApplicationDbContext DbContext { get; }

        public async Task<List<Category>> GetAll()
        {
            var categories = await DbContext.Categories.ToListAsync();
            return categories;
        }

    }
}
