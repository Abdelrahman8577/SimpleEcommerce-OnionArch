using Xunit;
using Moq;

using System.Collections.Generic;
using System.Threading.Tasks;


    public class ProductServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnit;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockUnit = new Mock<IUnitOfWork>();
            _productService = new ProductService(_mockUnit.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsProducts()
        {
            var products = new List<Product> { new Product { Id = 1, Name = "Laptop", Price = 1000 } };
            var mockRepo = new Mock<IProductRepository>();
            mockRepo.Setup(r => r.GetAllAsync(null)).ReturnsAsync(products);
            _mockUnit.Setup(u => u.Products).Returns(mockRepo.Object);

            var result = await _productService.GetAllAsync(null);

            Assert.Single(result);
            Assert.Equal("Laptop", ((List<Product>)result)[0].Name);
        }
    }

