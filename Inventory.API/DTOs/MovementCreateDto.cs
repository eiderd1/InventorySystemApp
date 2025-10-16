namespace Inventory.API.DTOs;
public class MovementCreateDto {
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string Type { get; set; } = "IN";
    public decimal Quantity { get; set; }
    public int UserId { get; set; }
    public string? Note { get; set; }
}
