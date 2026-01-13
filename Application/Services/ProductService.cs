public class ProductService : IProductService
{
    private readonly IUnitOfWork _unit;

    public ProductService(IUnitOfWork unit)
    {
        _unit = unit;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(int? categoryId)
        => await _unit.Products.GetAllAsync(categoryId);

    public async Task<Product?> GetByIdAsync(int id)
        => await _unit.Products.GetByIdAsync(id);

    public async Task<Product> CreateAsync(ProductCreateDto dto, string webRootPath)
    {
        string? imageName = null;
        if (dto.Image != null)
        {
            imageName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
            var path = Path.Combine(webRootPath, "uploads", imageName);
            using var stream = new FileStream(path, FileMode.Create);
            await dto.Image.CopyToAsync(stream);
        }

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            ImagePath = imageName
        };

        await _unit.Products.AddAsync(product);
        await _unit.SaveAsync();
        return product;
    }

    public async Task<Product?> UpdateAsync(int id, ProductUpdateDto dto, string webRootPath)
    {
        var product = await _unit.Products.GetByIdAsync(id);
        if (product == null) return null;

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;


        if (dto.Image != null)
        {
            // Delete old image
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                var oldPath = Path.Combine(webRootPath, "uploads", product.ImagePath);
                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            // Save new image
            var newImageName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
            var path = Path.Combine(webRootPath, "uploads", newImageName);
            using var stream = new FileStream(path, FileMode.Create);
            await dto.Image.CopyToAsync(stream);
            product.ImagePath = newImageName;
        }

        _unit.Products.Update(product);
        await _unit.SaveAsync();

        return product;
    }

    public async Task<bool> DeleteAsync(int id, string webRootPath)
    {
        var product = await _unit.Products.GetByIdAsync(id);
        if (product == null) return false;

        if (!string.IsNullOrEmpty(product.ImagePath))
        {
            var path = Path.Combine(webRootPath, "uploads", product.ImagePath);
            if (File.Exists(path))
                File.Delete(path);
        }

        _unit.Products.Delete(product);
        await _unit.SaveAsync();
        return true;
    }
}
