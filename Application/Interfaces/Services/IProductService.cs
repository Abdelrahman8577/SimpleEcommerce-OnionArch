public interface IProductService
{
    Task<IEnumerable<Product>> GetAllAsync(int? categoryId);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(ProductCreateDto dto, string webRootPath);
    Task<Product?> UpdateAsync(int id, ProductUpdateDto dto, string webRootPath);
    Task<bool> DeleteAsync(int id, string webRootPath);
}
