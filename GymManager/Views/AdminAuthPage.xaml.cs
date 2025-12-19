using GymManager.ViewModels;

namespace GymManager.Views;

public partial class AdminAuthPage : ContentPage
{
    public AdminAuthPage(string action)
    {
        InitializeComponent();
        BindingContext = new AdminAuthViewModel(Navigation, action);
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
