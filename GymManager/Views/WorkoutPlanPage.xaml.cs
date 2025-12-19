using GymManager.ViewModels;

namespace GymManager.Views;

public partial class WorkoutPlanPage : ContentPage
{
    public WorkoutPlanPage()
    {
        InitializeComponent();
        BindingContext = new WorkoutPlanViewModel();
    }
    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//HomePage");
    }
}
