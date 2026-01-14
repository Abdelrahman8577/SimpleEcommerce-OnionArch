using Xunit;
using Moq;

using System.Collections.Generic;
using System.Threading.Tasks;


    public class UserServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnit;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockUnit = new Mock<IUnitOfWork>();
            _userService = new UserService(_mockUnit.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsUsers()
        {
            var users = new List<User>
            {
                new User { Id = 1, Email = "a@test.com" },
                new User { Id = 2, Email = "b@test.com" }
            };

            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(users);
            _mockUnit.Setup(u => u.Users).Returns(mockRepo.Object);

            var result = await _userService.GetAllAsync();

            Assert.Equal(2, ((List<User>)result).Count);
        }

        [Fact]
        public async Task CreateAsync_AddsUser()
        {
            var user = new User { Email = "new@test.com" };
            var mockRepo = new Mock<IUserRepository>();
            mockRepo.Setup(r => r.AddAsync(user)).Returns(Task.CompletedTask);
            _mockUnit.Setup(u => u.Users).Returns(mockRepo.Object);
            _mockUnit.Setup(u => u.SaveAsync()).ReturnsAsync(1);

            var result = await _userService.CreateAsync(user);

            Assert.Equal("new@test.com", result.Email);
        }
    }

