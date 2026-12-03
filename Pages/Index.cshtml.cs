using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GroceryLists.Pages;

public class IndexModel : PageModel
{
    public string Greetee {get; set;} = "there";
    
    public void OnGet()
    {

    }
}
