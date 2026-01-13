

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public ICategoryRepository Categories { get; }
    public IProductRepository Products { get; }
    public IUserRepository Users { get; }
    public IWishlistRepository Wishlists { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        Categories = new CategoryRepository(context);
        Products = new ProductRepository(context);
        Users = new UserRepository(context);
        Wishlists = new WishlistRepository(context);
    }

    public async Task<int> SaveAsync()
        => await _context.SaveChangesAsync();
}
