using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GroceryLists.Tests;

public class PageIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PageIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = TestHelper.GetClient(factory);
    }

    [Fact]
    public async Task Get_IndexPage_ReturnsSuccessAndExpectedHtml()
    {
        // Act
        var response = await _client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Contains("Welcome to GroceryLists", html);
    }
}