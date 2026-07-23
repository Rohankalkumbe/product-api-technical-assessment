using AutoMapper;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;
using ProductApi.Domain.Exceptions;

namespace ProductApi.Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ItemDto> CreateAsync(CreateItemDto dto)
    {
        var productExists = await _unitOfWork.Products.GetByIdAsync(dto.ProductId)
            ?? throw new NotFoundException(nameof(Product), dto.ProductId);

        var item = new Item { ProductId = dto.ProductId, Quantity = dto.Quantity };

        await _unitOfWork.Items.AddAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ItemDto>(item);
    }

    public async Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Item), id);

        item.Quantity = dto.Quantity;

        _unitOfWork.Items.Update(item);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ItemDto>(item);
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Item), id);

        _unitOfWork.Items.Remove(item);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<ItemDto> GetByIdAsync(int id)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Item), id);

        return _mapper.Map<ItemDto>(item);
    }
}