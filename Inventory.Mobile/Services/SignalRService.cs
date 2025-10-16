using Microsoft.AspNetCore.SignalR.Client;
namespace Inventory.Mobile.Services;
public class SignalRService {
    private HubConnection? _connection;
    public event Action<int,int,decimal>? InventoryChanged;
    public async Task StartAsync(string hubUrl, string? token = null){
        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, opts => { if(!string.IsNullOrEmpty(token)) opts.AccessTokenProvider = () => Task.FromResult(token); })
            .WithAutomaticReconnect()
            .Build();
        _connection.On<object>("InventoryChanged", payload => {
            dynamic p = payload;
            InventoryChanged?.Invoke((int)p.productId, (int)p.warehouseId, (decimal)p.newQuantity);
        });
        await _connection.StartAsync();
    }
    public Task StopAsync() => _connection?.StopAsync() ?? Task.CompletedTask;
}
