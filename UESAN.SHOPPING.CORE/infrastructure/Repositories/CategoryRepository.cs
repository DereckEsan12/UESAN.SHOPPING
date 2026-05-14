using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UESAN.Shopping.CORE.core.Interfaces;
using UESAN.SHOPPING.CORE.Core.Entities;
using UESAN.SHOPPING.CORE.Core.interfaces;
using UESAN.SHOPPING.CORE.infrastructure.Data;

namespace UESAN.Shopping.CORE.infraestructure.Repositories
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
        public async Task UpdateCategory(Category category)
        {
            var existingCategory = await
                                    _context.Category.
                                    Where(c => c.Id == category.Id).
                                    FirstOrDefaultAsync();
            if (existingCategory != null)
            {
                existingCategory.Description = category.Description;
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteCategory(int id)
        {
            var existingCategory = await
                                    _context.Category.
                                    Where(c => c.Id == id).
                                    FirstOrDefaultAsync();
            if (existingCategory != null)
            {
                _context.Category.Remove(existingCategory);
                await _context.SaveChangesAsync();
            }
        }
        public async Task CreateCategory(Category category)
        {
            _context.Category.Add(category);
            await _context.SaveChangesAsync();
        }

    }
}