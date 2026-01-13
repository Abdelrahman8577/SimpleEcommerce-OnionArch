

using Microsoft.EntityFrameworkCore;

public class WishlistRepository : IWishlistRepository
{
    private readonly AppDbContext _context;

    public WishlistRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Wishlist wishlist)
        => await _context.Wishlists.AddAsync(wishlist);

    public async Task<Wishlist?> GetAsync(int userId, int productId)
        => await _context.Wishlists
            .FirstOrDefaultAsync(w =>
                w.UserId == userId && w.ProductId == productId);

    public async Task<bool> ExistsAsync(int userId, int productId)
        => await _context.Wishlists
            .AnyAsync(w => w.UserId == userId && w.ProductId == productId);

    public async Task<IEnumerable<Product>> GetUserWishlistAsync(int userId)
        => await _context.Wishlists
            .Include(w => w.Product)
            .ThenInclude(p => p.Category)
            .Where(w => w.UserId == userId)
            .Select(w => w.Product)
            .ToListAsync();

    public async Task<IEnumerable<Wishlist>> GetAllAsync()
    {
        return await _context.Wishlists
            .Include(w => w.User)
            .Include(w => w.Product)
            .ThenInclude(p => p.Category)
            .ToListAsync();
    }

    public void Delete(Wishlist wishlist)
        => _context.Wishlists.Remove(wishlist);
}
