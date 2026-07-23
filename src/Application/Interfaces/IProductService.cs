using ProductApi.Application.DTOs;

namespace ProductApi.Application.Interfaces;

public interface IProductService
{
    Task<ProductDto> CreateAsync(CreateProductDto dto, string user);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string user);
    Task DeleteAsync(int id);
    Task<ProductDto> GetByIdAsync(int id);
    Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize, string? search);
}
