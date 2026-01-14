using Xunit;
using Moq;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

public class AuthServiceTests
{
    private readonly AuthService _authService;
    private readonly Mock<IUnitOfWork> _unitMock = new();
    private readonly Mock<IConfiguration> _configMock = new();

    public AuthServiceTests()
    {
        // 1️⃣ إعداد IConfiguration Mock مع مفتاح طويل صالح لـ HS256
        _configMock.Setup(c => c["Jwt:Key"])
            .Returns("THIS_IS_A_VERY_LONG_SUPER_SECRET_KEY_FOR_TESTING_PURPOSES_1234567890");
        _configMock.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
        _configMock.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");

        // 2️⃣ إنشاء AuthService مع الـ mocks
        _authService = new AuthService(_unitMock.Object, _configMock.Object);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        // Arrange
        var testUser = new User
        {
            Id = 1,
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123")
        };

        _unitMock.Setup(u => u.Users.GetByEmailAsync(testUser.Email))
            .ReturnsAsync(testUser);

        var dto = new LoginDto
        {
            Email = testUser.Email,
            Password = "password123"
        };

        // Act
        var token = await _authService.LoginAsync(dto);

        // Assert
        Assert.NotNull(token);
        Assert.IsType<string>(token);
        Assert.True(token.Length > 0);
    }
}
