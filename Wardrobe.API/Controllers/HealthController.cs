using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using Wardrobe.Infrastructure.Persistence;

namespace Wardrobe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly WardrobeDbContext _context;

    public HealthController(WardrobeDbContext context)
    {
        _context = context;
    }

    [HttpGet("db-check")]
    public async Task<IActionResult> CheckDatabase()
    {
        try
        {
            bool canConnect = await _context.Database.CanConnectAsync();

            if (canConnect)
            {
                return Ok(new
                {
                    Status = "Online",
                    Database = "PostgreSQL Conectado Exitosamente",
                    Timestamp = DateTime.UtcNow
                });
            }

            return StatusCode(503, new
            {
                Status = "Offline",
                Database = "Desconectado"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Status = "Error",
                db = "disconnected",
                message = ex.Message
            });
        }
    }
}