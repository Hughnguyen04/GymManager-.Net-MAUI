using GymManager.ViewModels;
using Microsoft.Maui.Controls;

namespace GymManager.Views
{
    public partial class ViewManagerPage : ContentPage
    {
        public ViewManagerPage()
        {
            InitializeComponent();
            BindingContext = new ViewManagerViewModel();
        }
        private async void Back_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//HomePage");
        }
    }
}
