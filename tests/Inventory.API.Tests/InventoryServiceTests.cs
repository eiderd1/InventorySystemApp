using Xunit;
using Microsoft.EntityFrameworkCore;
using Inventory.API.Data;
using Inventory.API.Models;
using Inventory.API.Services;
using Microsoft.AspNetCore.SignalR;
using Moq;
using System.Threading.Tasks;

public class InventoryServiceTests {
    private ApplicationDbContext CreateDb(){
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task PostMovement_CreatesInventoryItem() {
        var db = CreateDb();
        var product = new Product { Name = "P1", Sku = "SKU1" };
        var wh = new Warehouse { Name = "W1" };
        db.Products.Add(product); db.Warehouses.Add(wh); await db.SaveChangesAsync();

        var hubMock = new Mock<IHubContext<Inventory.API.Hubs.InventoryHub>>();
        var clientsMock = new Mock<IHubClients>();
        var clientProxy = new Mock<IClientProxy>();
        clientsMock.Setup(c => c.All).Returns(clientProxy.Object);
        hubMock.Setup(h => h.Clients).Returns(clientsMock.Object);

        var svc = new InventoryService(db, hubMock.Object);
        var dto = new Inventory.API.DTOs.MovementCreateDto { ProductId = product.Id, WarehouseId = wh.Id, Type = "IN", Quantity = 5, UserId = 1 };
        await svc.PostMovementAsync(dto);

        var item = await db.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == product.Id && i.WarehouseId == wh.Id);
        Assert.NotNull(item);
        Assert.Equal(5, item.Quantity);
    }
}
