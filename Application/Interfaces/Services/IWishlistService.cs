public interface IWishlistService
{
    Task<IEnumerable<Wishlist>> GetAllAsync();
    Task<IEnumerable<Product>> GetByUserIdAsync(int userId);
    Task<Wishlist> AddAsync(int userId, int productId);
    Task<bool> RemoveAsync(int userId, int productId);
}
