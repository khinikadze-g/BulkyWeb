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

        public async Task<Category> Create(Category category)
        {
            await DbContext.AddAsync(category);
            await DbContext.SaveChangesAsync();
            return category;
        }

        public async Task<Category?> DeleteById(int id)
        {
            var existingCategory = await DbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCategory == null)
            {
                return null;
            }
            DbContext.Categories.Remove(existingCategory);
            await DbContext.SaveChangesAsync();
            return existingCategory;
        }

        public async Task<List<Category>> GetAll()
        {
            var categories = await DbContext.Categories.ToListAsync();
            return categories;
        }

        public async Task<Category?> GetById(int id)
        {
           return await DbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category?> Update(int id, Category category)
        {
            var updateCategory = await DbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (updateCategory == null)
            {
                return null;
            }
            updateCategory.Name = category.Name;
            updateCategory.DisplayOrder = category.DisplayOrder;
            await DbContext.SaveChangesAsync();
            return updateCategory;
        }
    }
}
