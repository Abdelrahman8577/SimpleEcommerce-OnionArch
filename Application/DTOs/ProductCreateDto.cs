using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

public class ProductCreateDto
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = null!;

    [Range(1, 1000000)]
    public decimal Price { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public IFormFile? Image { get; set; }
}

