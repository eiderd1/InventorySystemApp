using Microsoft.AspNetCore.Mvc;
using Inventory.API.Data;
using Inventory.API.DTOs;
using Inventory.API.Services;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase {
    private readonly ApplicationDbContext _db;
    private readonly IInventoryService _svc;
    public InventoryController(ApplicationDbContext db, IInventoryService svc){ _db = db; _svc = svc; }

    [HttpGet("warehouse/{warehouseId}")]
    public async Task<IActionResult> GetByWarehouse(int warehouseId){
        var items = await _db.InventoryItems
            .Include(i => i.Product)
            .Where(i => i.WarehouseId == warehouseId)
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("move")]
    public async Task<IActionResult> Move(MovementCreateDto dto){
        await _svc.PostMovementAsync(dto);
        return Ok();
    }
}
