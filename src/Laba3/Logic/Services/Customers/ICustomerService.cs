using Logic.DTOs;
using Logic.DTOs.Customers;

namespace Logic.Services.Customers;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetAllAsync(int page, int pageSize);
    Task<CustomerDto> GetByIdAsync(int id);
    Task<CustomerDto> CreateAsync(CustomerCreateDto dto);
    Task UpdateAsync(int id, CustomerUpdateDto dto);
    Task DeleteAsync(int id);
}