using GymManager.ViewModels;
using Microsoft.Maui.Controls;

namespace GymManager.Views
{
    public partial class AddMemberPage : ContentPage
    {
        public AddMemberPage()
        {
            InitializeComponent();
            BindingContext = new AddMemberViewModel();
        }

        private async void ViewMember_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ViewMemberPage");
        }

        private async void Back_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//HomePage");
        }
    }
}
