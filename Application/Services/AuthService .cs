using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unit;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork unit, IConfiguration config)
    {
        _unit = unit;
        _config = config;
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = hash
        };

        await _unit.Users.AddAsync(user);
        await _unit.SaveAsync();
    }

    public async Task<string> LoginAsync(LoginDto dto)
    {
        var user = await _unit.Users.GetByEmailAsync(dto.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return null;

        return JwtHelper.GenerateToken(user, _config);
    }
}
