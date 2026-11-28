namespace Domain.Filters;

public class ProductFilter : PaginationFilter
{
    public string? Name { get; set; }
    public int? CategoryId { get; set; }
    public int? CityId { get; set; }
    public int? UserId { get; set; }
    public bool? IsSellible { get; set; }
}
