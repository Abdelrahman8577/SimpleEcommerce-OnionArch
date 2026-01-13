using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _categoryService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        return category == null ? NotFound("Category not found") : Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name
        };

        if (string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Category name is required");

        await _categoryService.CreateAsync(category);
        return Ok(category);
    }

    // UPDATE category
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        var existingCategory = await _categoryService.GetByIdAsync(id);
        if (existingCategory == null)
            return NotFound("Category not found");  
        existingCategory.Name = dto.Name;

        await _categoryService.UpdateAsync(id, dto.Name);
        return Ok("Category updated successfully");
    }


    // DELETE category
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existingCategory = await _categoryService.GetByIdAsync(id);
        if (existingCategory == null)
            return NotFound("Category not found");

        var hasProducts = await _categoryService.HasProductsAsync(id); 
        if (hasProducts)
            return BadRequest("Cannot delete category with existing products");

        await _categoryService.DeleteAsync(id);
        return Ok("Category Deleted successfully");
    }
}

