using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Users;

public class UpdateUserDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [Phone]
    [MaxLength(20)]
    public string Phone { get; set; } = null!;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = null!;
}
