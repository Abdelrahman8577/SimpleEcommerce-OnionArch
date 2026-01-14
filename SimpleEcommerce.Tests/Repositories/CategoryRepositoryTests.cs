using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Xunit;

public class CategoryRepositoryTests
{
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCategories()
    {
        // Arrange
        using var context = GetInMemoryDb();
        context.Categories.AddRange(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Books" }
        );
        await context.SaveChangesAsync();

        var repo = new CategoryRepository(context);

        // Act
        var categories = await repo.GetAllAsync();

        // Assert
        Assert.Equal(2, categories.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectCategory()
    {
        // Arrange
        using var context = GetInMemoryDb();
        var category = new Category { Id = 1, Name = "Electronics" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repo = new CategoryRepository(context);

        // Act
        var result = await repo.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Electronics", result.Name);
    }

    [Fact]
    public async Task AddAsync_AddsCategory()
    {
        // Arrange
        using var context = GetInMemoryDb();
        var repo = new CategoryRepository(context);
        var category = new Category { Name = "Toys" };

        // Act
        await repo.AddAsync(category);
        await context.SaveChangesAsync();

        // Assert
        var saved = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Toys");
        Assert.NotNull(saved);
    }

    [Fact]
    public async Task Delete_RemovesCategory()
    {
        // Arrange
        using var context = GetInMemoryDb();
        var category = new Category { Id = 1, Name = "Electronics" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repo = new CategoryRepository(context);
        s
        // Act
        repo.Delete(category);
        await context.SaveChangesAsync();

        // Assert
        var deleted = await context.Categories.FindAsync(1);
        Assert.Null(deleted);
    }

    
}
