using System.ComponentModel.DataAnnotations;

public class WishlistCreateDto
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public int ProductId { get; set; }
}
