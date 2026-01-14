public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unit;

    public CategoryService(IUnitOfWork unit)
    {
        _unit = unit;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
        => await _unit.Categories.GetAllAsync();

    public async Task<Category?> GetByIdAsync(int id)
        => await _unit.Categories.GetByIdAsync(id);

    public async Task<Category> CreateAsync(Category category)
    {

        await _unit.Categories.AddAsync(category);
        await _unit.SaveAsync();
        return category;
    }

    public async Task UpdateAsync(int id, string name)
    {
        var category = await _unit.Categories.GetByIdAsync(id)
            ?? throw new Exception("Category not found");

        category.Name = name;
        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        if (await _unit.Categories.HasProductsAsync(id))
            throw new Exception("Cannot delete category with existing products");

        var category = await _unit.Categories.GetByIdAsync(id)
            ?? throw new Exception("Category not found");

        _unit.Categories.Delete(category);
        await _unit.SaveAsync();
    }
    public async Task<bool> HasProductsAsync(int id)
    {
        return await _unit.Categories.HasProductsAsync(id);
    }
}
