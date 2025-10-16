using System.Net.Http.Headers;
using System.Net.Http.Json;
using Inventory.Mobile.Models;

namespace Inventory.Mobile.Services;
public class ApiService {
    private HttpClient _http;
    public string BaseAddress { get; set; } = "http://host.docker.internal:5000/";

    public ApiService(){
        _http = new HttpClient { BaseAddress = new Uri(BaseAddress) };
    }
    public void SetBearer(string token){
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
    public async Task<LoginResponse> LoginAsync(LoginRequest req){
        var res = await _http.PostAsJsonAsync("api/auth/login", req);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<LoginResponse>() ?? throw new Exception("Invalid response");
    }
    public async Task<List<Warehouse>> GetWarehousesAsync(){
        var res = await _http.GetAsync("api/warehouses");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<Warehouse>>() ?? new List<Warehouse>();
    }
    public async Task<List<InventoryItem>> GetInventoryByWarehouseAsync(int warehouseId){
        var res = await _http.GetAsync($"api/inventory/warehouse/{warehouseId}");
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<List<InventoryItem>>() ?? new List<InventoryItem>();
    }
}
