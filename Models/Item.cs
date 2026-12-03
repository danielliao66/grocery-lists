namespace GroceryLists.Models;

public class Item
{
    public int Id { get; set; }
    public required string ProductName { get; set; }
    public required string StoreName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}