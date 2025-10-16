using Inventory.API.DTOs;
namespace Inventory.API.Services;
public interface IInventoryService {
    Task PostMovementAsync(MovementCreateDto dto);
}
