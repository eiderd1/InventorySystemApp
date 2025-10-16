using Inventory.API.Data;
using Inventory.API.DTOs;
using Inventory.API.Models;
using Microsoft.AspNetCore.SignalR;
using Inventory.API.Hubs;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Services;
public class InventoryService : IInventoryService {
    private readonly ApplicationDbContext _db;
    private readonly IHubContext<InventoryHub> _hub;
    public InventoryService(ApplicationDbContext db, IHubContext<InventoryHub> hub){
        _db = db; _hub = hub;
    }

    public async Task PostMovementAsync(MovementCreateDto dto){
        var mv = new Movement {
            ProductId = dto.ProductId,
            WarehouseId = dto.WarehouseId,
            Type = dto.Type,
            Quantity = dto.Quantity,
            UserId = dto.UserId,
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow
        };
        _db.Movements.Add(mv);
        // update inventory item
        var item = await _db.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == dto.ProductId && i.WarehouseId == dto.WarehouseId);
        if(item == null){
            item = new InventoryItem {
                ProductId = dto.ProductId,
                WarehouseId = dto.WarehouseId,
                Quantity = dto.Type == "IN" ? dto.Quantity : -dto.Quantity,
                UpdatedAt = DateTime.UtcNow
            };
            _db.InventoryItems.Add(item);
        } else {
            item.Quantity += dto.Type == "IN" ? dto.Quantity : -dto.Quantity;
            item.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        await _hub.Clients.All.SendAsync("InventoryChanged", new { productId = dto.ProductId, warehouseId = dto.WarehouseId, newQuantity = item.Quantity });
    }
}
