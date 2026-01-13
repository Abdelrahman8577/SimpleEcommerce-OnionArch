using Microsoft.EntityFrameworkCore;


    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }

         public DbSet<Wishlist> Wishlists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Wishlist>()
        .HasOne(w => w.User)
        .WithMany(u => u.Wishlists)
        .HasForeignKey(w => w.UserId);

        modelBuilder.Entity<Wishlist>()
        .HasOne(w => w.Product)
        .WithMany(p => p.Wishlists)
        .HasForeignKey(w => w.ProductId);
        //•	Composite unique index to prevent duplicate wishlist entries for the same user/product
        modelBuilder.Entity<Wishlist>()
        .HasIndex(w => new { w.UserId, w.ProductId })
        .IsUnique();
        // Explicit decimal precision for Price
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);
    }
}
