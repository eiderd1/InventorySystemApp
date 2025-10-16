namespace Inventory.API.Models;
public class Movement {
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public string Type { get; set; } = "IN";
    public decimal Quantity { get; set; }
    public int UserId { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}
