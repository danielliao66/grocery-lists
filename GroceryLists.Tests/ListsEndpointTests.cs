using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using GroceryLists.Models;

public class ListsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ListsEndpointTests(WebApplicationFactory<Program> factory)
    {
        // Creates an HttpClient wired directly to the in-memory test server
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetLists_ReturnsOkAndJson_WhenRouteIsValid()
    {
        // Act: Send an HTTP GET request through routing and middleware
        var response = await _client.GetAsync("/api/lists");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = await response.Content.ReadFromJsonAsync<List<Product>>();
        Assert.Equal("broccoli", items?[0].Name);
    }

    [Fact]
    public async Task Update_ReturnsOkAndJson_WhenItemExists()
    {
        // Act: Send an HTTP PUT request through routing and middleware
        var response = await _client.PutAsJsonAsync("/api/lists", new Product
        {
            Id = 6,
            Store = "aldi",
            IsChecked = false,
            Name = "pork",
            Notes = ""
        });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<Product>();
        Assert.True(!item?.IsChecked);
    }
}