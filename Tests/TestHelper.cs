using Microsoft.AspNetCore.Mvc.Testing;

namespace GroceryLists.Tests;

public static class TestHelper
{
    public static HttpClient GetClient(WebApplicationFactory<Program> factory)
    {
        var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        
        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseContentRoot(projectDir);
        }).CreateClient();
    }
}