using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    // Prevent JSON cycle
    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
