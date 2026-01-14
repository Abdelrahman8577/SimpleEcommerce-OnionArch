

public interface IUserRepository : IGenericRepository<User>
{
    Task<bool> ExistsAsync(int id);

    Task<User?> GetByEmailAsync(string email);
}
