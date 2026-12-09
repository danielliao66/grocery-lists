using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroceryLists.Models;

namespace GroceryLists.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ListsController> _logger;

    public ListsController(AppDbContext context, ILogger<ListsController> logger)
    {
        _context = context;
        _logger = logger;
    }
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var items = await _context.Items.ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        _context.Items.Add(product);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Item '{ProductName}' added for '{StoreName}'", product.Name, product.Store);
        return Ok(product);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Product product)
    {
        _context.Items.Update(product);
        await _context.SaveChangesAsync();
        return Ok(product);
    }
}