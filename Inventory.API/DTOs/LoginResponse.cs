namespace Inventory.API.DTOs;
public class LoginResponse {
    public string AccessToken { get; set; } = null!;
    public string Username { get; set; } = null!;
}
