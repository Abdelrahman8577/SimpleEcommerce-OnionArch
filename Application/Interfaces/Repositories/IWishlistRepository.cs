

public interface IWishlistRepository
{
    Task AddAsync(Wishlist wishlist);
    Task<Wishlist?> GetAsync(int userId, int productId);
    Task<bool> ExistsAsync(int userId, int productId);
    Task<IEnumerable<Product>> GetUserWishlistAsync(int userId);
    Task<IEnumerable<Wishlist>> GetAllAsync();
    void Delete(Wishlist wishlist);
}
