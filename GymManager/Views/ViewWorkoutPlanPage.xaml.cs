using Microsoft.Maui.Controls;

namespace GymManager.Views
{
    public partial class ViewWorkoutPlanPage : ContentPage
    {
        public ViewWorkoutPlanPage()
        {
            InitializeComponent();
        }
        private async void Back_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//HomePage");
        }
    }
}
