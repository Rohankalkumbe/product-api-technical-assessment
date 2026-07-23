using AutoMapper;
using FluentAssertions;
using Moq;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Application.Mapping;
using ProductApi.Application.Services;
using ProductApi.Domain.Entities;
using ProductApi.Domain.Exceptions;
using Xunit;

namespace Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly IMapper _mapper;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _unitOfWorkMock.Setup(u => u.Products).Returns(_productRepositoryMock.Object);

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _sut = new ProductService(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public async Task CreateAsync_Should_AddProduct_And_ReturnDto()
    {
        var dto = new CreateProductDto { ProductName = "Test Product" };

        var result = await _sut.CreateAsync(dto, "tester");

        result.ProductName.Should().Be("Test Product");
        _productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_Should_ThrowNotFoundException_When_ProductDoesNotExist()
    {
        _productRepositoryMock.Setup(r => r.GetByIdWithItemsAsync(It.IsAny<int>()))
            .ReturnsAsync((Product?)null);

        Func<Task> act = async () => await _sut.GetByIdAsync(999);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_Should_UpdateProduct_When_ProductExists()
    {
        var existing = new Product { Id = 1, ProductName = "Old Name", CreatedBy = "seed", CreatedOn = DateTime.UtcNow };
        _productRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        var dto = new UpdateProductDto { ProductName = "New Name" };
        var result = await _sut.UpdateAsync(1, dto, "tester");

        result.ProductName.Should().Be("New Name");
        _productRepositoryMock.Verify(r => r.Update(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_RemoveProduct_When_ProductExists()
    {
        var existing = new Product { Id = 1, ProductName = "To Delete" };
        _productRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await _sut.DeleteAsync(1);

        _productRepositoryMock.Verify(r => r.Remove(existing), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetPagedAsync_Should_NormalizeInvalidPaging_Values()
    {
        _productRepositoryMock
            .Setup(r => r.GetPagedAsync(1, 10, null))
            .ReturnsAsync((new List<Product>(), 0));

        var result = await _sut.GetPagedAsync(pageNumber: -5, pageSize: 500, search: null);

        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
    }
}
