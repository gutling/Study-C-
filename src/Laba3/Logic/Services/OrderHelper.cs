using Microsoft.EntityFrameworkCore;
using Storage;

namespace Logic.Services;

public static class OrderHelper
{
    public static async Task RecalculateOrderTotalAsync(int orderId, AppDbContext context)
    {
        var order = await context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return;

        order.TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);
        await context.SaveChangesAsync();
    }
}