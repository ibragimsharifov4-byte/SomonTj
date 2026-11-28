namespace Application.DTOs.Products;

public class GetProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Views { get; set; }
    public int Likes { get; set; }
    public string? Direction { get; set; }
    public bool IsSellible { get; set; }
    public DateTime CreateAt { get; set; }
    public int CategoryId { get; set; }
    public int CityId { get; set; }
    public int UserId { get; set; }
}
