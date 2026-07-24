using System.Net;
using System.Net.Http.Json;
using LibraryCatalog.Api.Data;
using LibraryCatalog.Api.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryCatalog.Api.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"library-test-{Guid.NewGuid()}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(AppDbContext))
                .ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={_dbPath}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }
}

public class CatalogItemsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CatalogItemsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetItems_ReturnsSeededItems()
    {
        var response = await _client.GetAsync("/api/items");

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<PagedCatalogItemsResponse>();
        Assert.NotNull(payload);
        Assert.True(payload.TotalCount >= 8);
        Assert.NotEmpty(payload.Items);
        Assert.Contains(payload.Items, i => i.Title == "Dune");
    }

    [Fact]
    public async Task GetItems_FiltersByGenre()
    {
        var response = await _client.GetAsync("/api/items?genre=Horror");

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<PagedCatalogItemsResponse>();
        Assert.NotNull(payload);
        Assert.All(payload.Items, item => Assert.Equal("Horror", item.Genre));
        Assert.Contains(payload.Items, i => i.Title == "The Shining");
    }

    [Fact]
    public async Task GetItems_FiltersBySearchQuery()
    {
        var response = await _client.GetAsync("/api/items?q=Gatsby");

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<PagedCatalogItemsResponse>();
        Assert.NotNull(payload);
        Assert.Single(payload.Items);
        Assert.Equal("The Great Gatsby", payload.Items[0].Title);
    }

    [Fact]
    public async Task GetItemById_Returns404ForMissingId()
    {
        var response = await _client.GetAsync("/api/items/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(error);
        Assert.Contains("999999", error.Error);
    }
}

public record ErrorResponse(string Error);
