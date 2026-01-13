public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _unit;

    public WishlistService(IUnitOfWork unit)
    {
        _unit = unit;
    }

    // ---------------- Get all wishlists
    public async Task<IEnumerable<Wishlist>> GetAllAsync()
    {
        // نفترض إن _unit.Wishlists له ميثود GetAllAsync
        return await _unit.Wishlists.GetAllAsync();
    }

    // ---------------- Get wishlist for a specific user
    public async Task<IEnumerable<Product>> GetByUserIdAsync(int userId)
    {
        return await _unit.Wishlists.GetUserWishlistAsync(userId);
    }

    // ---------------- Add
    public async Task<Wishlist> AddAsync(int userId, int productId)
    {
        if (!await _unit.Users.ExistsAsync(userId))
            throw new Exception("User not found");

        if (!await _unit.Products.ExistsAsync(productId))
            throw new Exception("Product not found");

        if (await _unit.Wishlists.ExistsAsync(userId, productId))
            throw new Exception("Product already in wishlist");

        var wishlist = new Wishlist
        {
            UserId = userId,
            ProductId = productId
        };

        await _unit.Wishlists.AddAsync(wishlist);
        await _unit.SaveAsync();

        return wishlist;
    }

    // ---------------- Remove
    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        var wishlist = await _unit.Wishlists.GetAsync(userId, productId);
        if (wishlist == null) return false;

        _unit.Wishlists.Delete(wishlist);
        await _unit.SaveAsync();
        return true;
    }
}
