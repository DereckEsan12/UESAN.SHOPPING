using System;
using System.Collections.Generic;
using System.Text;
using UESAN.SHOPPING.CORE.Core.DTOs;
using UESAN.SHOPPING.CORE.Core.Entities;
using UESAN.SHOPPING.CORE.Core.interfaces;

namespace UESAN.SHOPPING.CORE.Core.Services
{
    public class CategoryServices : ICategoryServices
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryServices(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryListDTO>> GetCategories()
        {
            var categories = await _categoryRepository.GetCategories();
            var categoriesDTO = new List<CategoryListDTO>();

            foreach (var category in categories)
            {
                var categoryDTO = new CategoryListDTO()
                {
                    Id = category.Id,
                    Description = category.Description
                };
                categoriesDTO.Add(categoryDTO);
            }
            return categoriesDTO;
        }

        public async Task<CategoryListDTO> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);

            if (category == null)
            {
                return null;
            }
            ;
            var categoryDTO = new CategoryListDTO()
            {
                Id = category.Id,
                Description = category.Description
            };
            return categoryDTO;
        }

        public async Task CreateCategory(CategoryCreateDTO categoryCreateDTO)
        {
            var category = new Category()
            {
                Description = categoryCreateDTO.Description,
                IsActive = true
            };
            await _categoryRepository.CreateCategory(category);
        }

        public async Task UpdateCategory(CategoryUpdateDTO categoryUpdateDTO)
        {
            var existingCategory = await _categoryRepository.GetCategoryById(categoryUpdateDTO.Id);
            if (existingCategory != null)
            {
                existingCategory.Description = categoryUpdateDTO.Description;
                await _categoryRepository.UpdateCategory(existingCategory);
            }
        }

        public async Task DeleteCategory(CategoryDeleteDTO categoryDeleteDTO)
        {
            await _categoryRepository.DeleteCategory(categoryDeleteDTO.Id);
        }
    }
}
