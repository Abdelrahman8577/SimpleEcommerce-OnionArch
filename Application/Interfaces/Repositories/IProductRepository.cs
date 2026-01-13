

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetAllAsync(int? categoryId);
    Task<bool> ExistsAsync(int id);
}
