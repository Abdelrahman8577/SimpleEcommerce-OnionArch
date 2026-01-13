

public interface IUnitOfWork
{
    ICategoryRepository Categories { get; }
    IProductRepository Products { get; }
    IUserRepository Users { get; }
    IWishlistRepository Wishlists { get; }

    Task<int> SaveAsync();
}
