using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Product
    {
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Range(1, double.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    public int? CategoryId { get; set; }

    public string? ImagePath { get; set; }

    public Category? Category { get; set; }
    [JsonIgnore]
    public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();


}

