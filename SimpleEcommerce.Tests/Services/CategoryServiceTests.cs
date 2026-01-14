using Xunit;
using Moq;

using System.Collections.Generic;
using System.Threading.Tasks;

    public class CategoryServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnit;
        private readonly CategoryService _categoryService;

        public CategoryServiceTests()
        {
            _mockUnit = new Mock<IUnitOfWork>();
            _categoryService = new CategoryService(_mockUnit.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsCategories()
        {
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Books" }
            };

            var mockRepo = new Mock<ICategoryRepository>();
            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);
            _mockUnit.Setup(u => u.Categories).Returns(mockRepo.Object);

            var result = await _categoryService.GetAllAsync();

            Assert.Equal(2, ((List<Category>)result).Count);
        }

        [Fact]
        public async Task CreateAsync_AddsCategory()
        {
            var category = new Category { Name = "Toys" };
            var mockRepo = new Mock<ICategoryRepository>();
            mockRepo.Setup(r => r.AddAsync(category)).Returns(Task.CompletedTask);
            _mockUnit.Setup(u => u.Categories).Returns(mockRepo.Object);
            _mockUnit.Setup(u => u.SaveAsync()).ReturnsAsync(1);

            var result = await _categoryService.CreateAsync(category);

            Assert.Equal("Toys", result.Name);
        }
    }

