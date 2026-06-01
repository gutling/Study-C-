namespace Logic.DTOs.Products;

public class ProductUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Stock { get; set; }
}