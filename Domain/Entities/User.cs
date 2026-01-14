using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
public class User
    {
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    public string PasswordHash { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; }



    [JsonIgnore]
    public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();

    }

