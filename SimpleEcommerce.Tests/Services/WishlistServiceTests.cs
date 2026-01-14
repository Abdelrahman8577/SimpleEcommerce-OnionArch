using Xunit;
using Moq;

using System.Collections.Generic;
using System.Threading.Tasks;


    public class WishlistServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnit;
        private readonly WishlistService _wishlistService;

        public WishlistServiceTests()
        {
            _mockUnit = new Mock<IUnitOfWork>();
            _wishlistService = new WishlistService(_mockUnit.Object);
        }

        [Fact]
        public async Task AddAsync_AddsWishlistItem()
        {
            var userId = 1;
            var productId = 2;

        var mockUsers = new Mock<IUserRepository>();
        mockUsers.Setup(u => u.ExistsAsync(userId)).ReturnsAsync(true);

        var mockProducts = new Mock<IProductRepository>();
        mockProducts.Setup(p => p.ExistsAsync(productId)).ReturnsAsync(true);

        var mockWishlist = new Mock<IWishlistRepository>();
        mockWishlist.Setup(w => w.ExistsAsync(userId, productId)).ReturnsAsync(false);
        mockWishlist.Setup(w => w.AddAsync(It.IsAny<Wishlist>())).Returns(Task.CompletedTask);

        _mockUnit.Setup(u => u.Users).Returns(mockUsers.Object);
        _mockUnit.Setup(u => u.Products).Returns(mockProducts.Object);
        _mockUnit.Setup(u => u.Wishlists).Returns(mockWishlist.Object);
        _mockUnit.Setup(u => u.SaveAsync()).ReturnsAsync(1);


        await _wishlistService.AddAsync(userId, productId);

            mockWishlist.Verify(r => r.AddAsync(It.IsAny<Wishlist>()), Times.Once);
        }

        [Fact]
        public async Task GetUserWishlistAsync_ReturnsProducts()
        {
            var userId = 1;
            var products = new List<Product> { new Product { Name = "Laptop" } };
            var mockRepo = new Mock<IWishlistRepository>();
            mockRepo.Setup(r => r.GetUserWishlistAsync(userId)).ReturnsAsync(products);
            _mockUnit.Setup(u => u.Wishlists).Returns(mockRepo.Object);

            var result = await _wishlistService.GetByUserIdAsync(userId);

            Assert.Single(result);
        }
    }

