using Logic.DTOs;
using Logic.DTOs.OrderItems;

namespace Logic.Services.OrderItems;

public interface IOrderItemService
{
    Task<PagedResult<OrderItemDto>> GetAllAsync(int? orderId, int page, int pageSize);
    Task<OrderItemDto> GetByIdAsync(int id);
    Task<OrderItemDto> CreateAsync(OrderItemCreateDto dto, int orderId);
    Task UpdateAsync(int id, OrderItemUpdateDto dto);
    Task DeleteAsync(int id);
}