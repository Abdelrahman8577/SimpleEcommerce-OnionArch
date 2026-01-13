

using Microsoft.EntityFrameworkCore;

public class CategoryRepository
    : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<bool> HasProductsAsync(int categoryId)
        => await _context.Products.AnyAsync(p => p.CategoryId == categoryId);
}
