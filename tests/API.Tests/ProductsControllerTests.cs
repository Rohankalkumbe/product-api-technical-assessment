using System.Linq;
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductApi.Application.DTOs;
using ProductApi.Infrastructure.Data;
using Xunit;

namespace API.Tests;

public class ProductsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductsControllerTests(WebApplicationFactory<Program> factory)
    {
        var configuredFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Swap the SQL Server DbContext for an in-memory one so tests
                // run without a real database, and skip the auto-migration.
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor is not null) services.Remove(descriptor);

                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseInMemoryDatabase("ProductApiTestDb"));
            });
        });

        _client = configuredFactory.CreateClient();
    }

    [Fact]
    public async Task GetAll_Should_Return_Ok()
    {
        var response = await _client.GetAsync("/api/v1/products");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetById_Should_Return_NotFound_ForMissingProduct()
    {
        var response = await _client.GetAsync("/api/v1/products/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_Should_Return_Unauthorized_WithoutToken()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/products", new CreateProductDto { ProductName = "New" });
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
