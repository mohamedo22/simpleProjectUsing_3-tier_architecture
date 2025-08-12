using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using tranProject.BusinessLL.Services.CatService;
using tranProject.BusinessLL.DTOs;

namespace tranProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }
        [HttpGet]
        public ActionResult<List<CategoryDTO>> GetAllCategories()
        {
            var categories = categoryService.GetAllCategories();
            return Ok(categories);
        }
        [HttpPost]
        public IActionResult addNewCategory(CategoryDTO categoryDTO)
        {
            if (categoryDTO == null)
            {
                return BadRequest("Category data is null");
            }
            categoryService.AddCategory(categoryDTO);
            return Ok("Category has been added");
        }
        [HttpDelete("{id}")]
        public IActionResult deleteCategory(int id)
        {
            var (isDeleted, message) = categoryService.DeleteCategory(id);
            if (isDeleted)
            {
                return Ok(message);
            }
            else
            {
                return BadRequest(message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult updateCategory(CategoryDTO categoryDTO, int id)
        {
            if (categoryDTO == null)
            {
                return BadRequest("Category data is null");
            }
            var (isUpdated, message) = categoryService.UpdateCategory(categoryDTO, id);
            if (isUpdated)
            {
                return Ok(message);
            }
            else
            {
                return BadRequest(message);
            }
        }
    }
}
