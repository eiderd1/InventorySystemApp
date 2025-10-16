using Microsoft.AspNetCore.Mvc;
using Inventory.API.Data;
using Inventory.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase {
    private readonly ApplicationDbContext _db;
    public WarehousesController(ApplicationDbContext db){ _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Warehouses.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Warehouse w){
        _db.Warehouses.Add(w);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = w.Id }, w);
    }
}
