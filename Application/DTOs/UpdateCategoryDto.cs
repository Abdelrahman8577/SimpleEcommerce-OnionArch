using System.ComponentModel.DataAnnotations;

public class UpdateCategoryDto
{
    [Required]
    [MinLength(3)]
    public string Name { get; set; } = null!;
}
