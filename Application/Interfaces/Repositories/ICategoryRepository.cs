

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<bool> HasProductsAsync(int categoryId);
}
