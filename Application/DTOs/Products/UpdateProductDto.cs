using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Products;

public class UpdateProductDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Direction { get; set; }

    public bool IsSellible { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }
}
