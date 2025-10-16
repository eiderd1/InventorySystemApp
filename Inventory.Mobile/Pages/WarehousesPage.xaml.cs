using Microsoft.Maui.Controls;
using Inventory.Mobile.Services;
using Inventory.Mobile.Models;

namespace Inventory.Mobile.Pages;
public partial class WarehousesPage : ContentPage {
    private readonly ApiService _api;
    public WarehousesPage(ApiService api) {
        InitializeComponent();
        _api = api;
        Load();
    }
    private async void Load(){
        var items = await _api.GetWarehousesAsync();
        ListWarehouses.ItemsSource = items;
    }
}
