

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
   
    Task<Category> CreateAsync(Category category);
    Task UpdateAsync(int id, string name);
    Task DeleteAsync(int id);
    Task<bool> HasProductsAsync(int id);

}
