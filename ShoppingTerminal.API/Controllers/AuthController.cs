using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;

namespace ShoppingTerminal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        string login,
        string password)
    {
        var user =
            await _context.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x =>
                    x.Login == login &&
                    x.Password == password);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok(user);
    }
}