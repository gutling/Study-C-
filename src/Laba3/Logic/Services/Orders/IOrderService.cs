using Logic.DTOs;
using Logic.DTOs.Orders;

namespace Logic.Services.Orders;

public interface IOrderService
{
    Task<PagedResult<OrderDto>> GetAllAsync(int? customerId, DateTime? from, DateTime? to, int page, int pageSize);
    Task<OrderDto> GetByIdAsync(int id);
    Task<OrderDto> CreateAsync(OrderCreateDto dto);
    Task UpdateDateAsync(int id, OrderUpdateDto dto);
    Task DeleteAsync(int id);
}