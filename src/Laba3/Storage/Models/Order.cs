namespace Storage.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }

    // Внешний ключ
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    // Навигационное свойство
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}