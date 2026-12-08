using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroceryLists.Models;

namespace GroceryLists.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ListsController(AppDbContext context)
    {
        _context = context;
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