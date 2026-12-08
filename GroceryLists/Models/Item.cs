namespace GroceryLists.Models;

public class Item
{
    public int? Id { get; set; } = null;
    public bool IsChecked { get; set; } = false;
    public string ProductName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Mode { get; set; } = "view";
    public string DraftNote { get; set; } = string.Empty;
}