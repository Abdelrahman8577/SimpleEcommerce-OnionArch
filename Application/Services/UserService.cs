public class UserService : IUserService
{
    private readonly IUnitOfWork _unit;

    public UserService(IUnitOfWork unit)
    {
        _unit = unit;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
        => await _unit.Users.GetAllAsync();

    public async Task<User> CreateAsync(User user)
    {
        await _unit.Users.AddAsync(user);
        await _unit.SaveAsync();
        return user;
    }
}
