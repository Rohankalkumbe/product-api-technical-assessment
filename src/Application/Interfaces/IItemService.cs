using ProductApi.Application.DTOs;

namespace ProductApi.Application.Interfaces;

public interface IItemService
{
    Task<ItemDto> CreateAsync(CreateItemDto dto);
    Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto);
    Task DeleteAsync(int id);
    Task<ItemDto> GetByIdAsync(int id);
}