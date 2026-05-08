using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using UESAN.SHOPPING.CORE.Core.Entities;
using UESAN.SHOPPING.CORE.Core.interfaces;
using UESAN.SHOPPING.CORE.infrastructure.Data;

namespace UESAN.SHOPPING.CORE.infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly StoreDbContext _context;

        public CategoryRepository(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await _context.Category.ToListAsync();
        }
        public async Task<Category> GetCategoryById(int id)
        {
            return await _context.Category.Where(c => c.Id == id).FirstOrDefaultAsync();
        }
        //create Category
        public async Task CreateCategory(Category category)
        {
            _context.Category.Add(category);
            await _context.SaveChangesAsync();
        }
        //update Category
        public async Task UpdateCategory(Category category)
        {
            var existingCategory = await
                                 _context
                                 .Category
                                 .Where(c => c.Id == category.Id)
                                 .FirstOrDefaultAsync();
            if (existingCategory != null)
            {
                existingCategory.Description = category.Description;
                await _context.SaveChangesAsync();
            }
        }
        //delete Category
        public async Task DeleteCategory(int id)
        {
            var existingCategory = await _context
                                .Category
                                .Where(c => c.Id == id)
                                .FirstOrDefaultAsync();
            if (existingCategory != null)
            {
                _context.Category.Remove(existingCategory);
                await _context.SaveChangesAsync();
            }
        }
    }
}
