using Microsoft.Maui.Controls;
using Inventory.Mobile.Services;
using Inventory.Mobile.Models;

namespace Inventory.Mobile;
public partial class MainPage : ContentPage {
    private readonly ApiService _api = new ApiService();
    public MainPage() {
        InitializeComponent();
    }
    private async void OnLoginClicked(object sender, EventArgs e){
        var req = new LoginRequest { Username = Username.Text ?? "", Password = Password.Text ?? "" };
        try {
            var res = await _api.LoginAsync(req);
            await DisplayAlert("OK", $"Bienvenido {res.Username}", "OK");
            // navigate to warehouses page
            await Navigation.PushAsync(new Pages.WarehousesPage(_api));
        } catch(Exception ex){
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
