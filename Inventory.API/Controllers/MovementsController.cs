using Microsoft.AspNetCore.Mvc;
using Inventory.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MovementsController : ControllerBase {
    private readonly ApplicationDbContext _db;
    public MovementsController(ApplicationDbContext db){ _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Movements.ToListAsync());
}
