using Microsoft.EntityFrameworkCore;
using GroceryLists.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Items { get; set; }
}