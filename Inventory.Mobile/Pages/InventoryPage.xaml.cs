using Microsoft.Maui.Controls;
using Inventory.Mobile.Services;
using Inventory.Mobile.Models;

namespace Inventory.Mobile.Pages;
public partial class InventoryPage : ContentPage {
    private readonly ApiService _api;
    private readonly int _warehouseId;
    public InventoryPage(ApiService api, int warehouseId) {
        InitializeComponent();
        _api = api;
        _warehouseId = warehouseId;
        Load();
    }
    private async void Load(){
        var items = await _api.GetInventoryByWarehouseAsync(_warehouseId);
        ListInventory.ItemsSource = items;
    }
}
