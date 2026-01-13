

public interface IUserRepository : IGenericRepository<User>
{
    Task<bool> ExistsAsync(int id);
}
