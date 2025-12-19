using GymManager.ViewModels;

namespace GymManager.Views;

public partial class ViewPaymentPage : ContentPage
{
    public ViewPaymentPage()
    {
        InitializeComponent();
        BindingContext = new ViewPaymentViewModel();
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//HomePage");
    }
}
