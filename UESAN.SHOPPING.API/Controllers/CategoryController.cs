using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UESAN.Shopping.CORE.core.Interfaces;
using UESAN.SHOPPING.CORE.Core.DTOs;
using UESAN.SHOPPING.CORE.Core.Entities;
using UESAN.SHOPPING.CORE.Core.interfaces;

namespace UESAN.Shopping.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryServices _categoryServices;

        public CategoryController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }

        [HttpGet]

        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryServices.GetCategories();
            return Ok(categories);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryServices.GetCategoryById(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }


        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDTO categoryCreateDTO)
        {
            if (categoryCreateDTO == null)
                return BadRequest();

            await _categoryServices.CreateCategory(categoryCreateDTO);

            return Ok(new { message = "Category created successfully" });
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDTO categoryUpdateDTO)
        {
            if (categoryUpdateDTO == null)
                return BadRequest();

            if (id != categoryUpdateDTO.Id)
                return BadRequest("El ID de la URL no coincide con el ID del body");

            await _categoryServices.UpdateCategory(categoryUpdateDTO);

            return Ok(new { message = "Category updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory([FromBody] CategoryDeleteDTO categoryDeleteDTO)
        {
            await _categoryServices.DeleteCategory(categoryDeleteDTO);

            return Ok(new { message = "Category deleted successfully" });
        }
    }

}