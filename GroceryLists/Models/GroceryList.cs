namespace GroceryLists.Models;

public class GroceryList
{
    public bool IsExpanded { get; set; } = true;
    public string StoreName { get; set; } = string.Empty;
    public List<Item> Items { get; set; } = [];
    public string Mode { get; set; } = "view";
    public Item DraftItem { get; set; } = new();
}