using Logic.DTOs;
using Logic.DTOs.Products;

namespace Logic.Services.Products;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetAllAsync(int page, int pageSize);
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(ProductCreateDto dto);
    Task UpdateAsync(int id, ProductUpdateDto dto);
    Task DeleteAsync(int id);
}