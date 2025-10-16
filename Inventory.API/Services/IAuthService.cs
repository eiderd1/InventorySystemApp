using Inventory.API.Models;
namespace Inventory.API.Services;
public interface IAuthService {
    string GenerateJwtToken(User user);
    bool VerifyPassword(string password, string storedHash);
}
