using Xunit;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

public class ProductRepositoryTests
{
    private readonly AppDbContext _context;
    private readonly ProductRepository _repo;


    public ProductRepositoryTests()
    {
        // In-memory DbContext
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _repo = new ProductRepository(_context);
    }
    private AppDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // unique DB per test
            .Options;

        return new AppDbContext(options);
    }


    [Fact]
    public async Task AddAsync_AddsProduct()
    {
        var product = new Product { Name = "Laptop", Price = 1000, CategoryId = 1 };
        await _repo.AddAsync(product);
        await _context.SaveChangesAsync();

        var dbProduct = await _context.Products.FirstOrDefaultAsync(p => p.Name == "Laptop");
        Assert.NotNull(dbProduct);
        Assert.Equal(1000, dbProduct.Price);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByCategory()
    {
        _context.Categories.Add(new Category { Id = 1, Name = "Electronics" });
        await _context.SaveChangesAsync();

        _context.Products.AddRange(
            new Product { Name = "Laptop", Price = 1000, CategoryId = 1 },
            new Product { Name = "Phone", Price = 500, CategoryId = 2 }
        );
        await _context.SaveChangesAsync();

        var result = await _repo.GetAllAsync(1);

        Assert.Single(result);
        Assert.Equal("Laptop", result.First().Name);
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrueIfExists()
    {
        var product = new Product { Name = "Laptop", Price = 1000, CategoryId = 1 };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var exists = await _repo.ExistsAsync(product.Id);
        Assert.True(exists);
    }
}
