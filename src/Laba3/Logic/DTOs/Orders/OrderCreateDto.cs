using Logic.DTOs.OrderItems;

namespace Logic.DTOs.Orders;

public class OrderCreateDto
{
    public int CustomerId { get; set; }
    public List<OrderItemCreateDto> Items { get; set; } = new();
}