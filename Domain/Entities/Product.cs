using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Views { get; set; }

    [Range(0, int.MaxValue)]
    public int Likes { get; set; }

    [MaxLength(500)]
    public string? Direction { get; set; }

    public bool IsSellible { get; set; }

    public DateTime CreateAt { get; set; } = DateTime.UtcNow;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    [Range(1, int.MaxValue)]
    public int CityId { get; set; }

    public City? City { get; set; }

    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    public User? User { get; set; }
}
