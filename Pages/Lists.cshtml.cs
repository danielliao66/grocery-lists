using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace GroceryLists.Pages;

[Authorize]
public class ListsModel : PageModel
{   
    public string Store {get; set;} = "no";
    
    public void OnGet()
    {

    }

    public void OnPostAddStore()
    {
        Store = "yes";
    }
}