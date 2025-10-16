namespace Inventory.Mobile.Models;
public class LoginRequest { public string Username { get; set; } = null!; public string Password { get; set; } = null!; }
public class LoginResponse { public string AccessToken { get; set; } = null!; public string Username { get; set; } = null!; }
public class Warehouse { public int Id { get; set; } public string Name { get; set; } = null!; public string? Location { get; set; } }
public class Product { public int Id { get; set; } public string Sku { get; set; } = null!; public string Name { get; set; } = null!; }
public class InventoryItem { public int Id { get; set; } public Product Product { get; set; } = null!; public decimal Quantity { get; set; } }
