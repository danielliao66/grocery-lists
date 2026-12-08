namespace GroceryLists.Models;

public class Product
{
    public int? Id { get; set; } = null;
    public required string Store { get; set; }
    public required bool IsChecked { get; set; }
    public required string Name { get; set; }
    public required string Notes { get; set; }
}