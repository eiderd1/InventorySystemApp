using Microsoft.Maui.Controls;
namespace Inventory.Mobile;
public partial class App : Application {
    public App() {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage());
    }
}
