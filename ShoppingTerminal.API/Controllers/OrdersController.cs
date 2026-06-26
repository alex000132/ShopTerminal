using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;
using ShoppingTerminal.Data.Models;

namespace ShoppingTerminal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        return Ok(
            await _context.Orders
                .Include(x => x.User)
                .Include(x => x.OrderStatus)
                .ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        Order order)
    {
        _context.Orders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(order);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        int statusId)
    {
        var order =
            await _context.Orders
                .FirstOrDefaultAsync(x =>
                    x.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        order.OrderStatusId = statusId;

        await _context.SaveChangesAsync();

        return Ok();
    }
}