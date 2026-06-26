using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;

namespace ShoppingTerminal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        return Ok(
            await _context.Products
                .Include(x => x.Category)
                .Include(x => x.Manufacturer)
                .ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(
        int id)
    {
        var product =
            await _context.Products
                .Include(x => x.Category)
                .Include(x => x.Manufacturer)
                .FirstOrDefaultAsync(x =>
                    x.ProductId == id);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }
}