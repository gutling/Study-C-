namespace Storage.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Stock { get; set; }

    // Навигационное свойство
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}