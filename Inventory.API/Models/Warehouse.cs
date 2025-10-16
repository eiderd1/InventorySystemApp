namespace Inventory.API.Models;
public class Warehouse {
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Location { get; set; }
}
