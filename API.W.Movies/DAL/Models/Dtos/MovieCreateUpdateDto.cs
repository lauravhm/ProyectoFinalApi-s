using System.ComponentModel.DataAnnotations;

public class MovieCreateUpdateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int Duration { get; set; }

    [MaxLength(300)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(10)]
    public string Clasification { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }
}
