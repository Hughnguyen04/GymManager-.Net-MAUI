using GymManager.ViewModels;

namespace GymManager.Views
{
    public partial class HomePage : ContentPage
    {
        public  HomePage()
        {
            InitializeComponent();
            BindingContext = new LoginViewModel();
        }

        private async void AddMember_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//AddMemberPage");
        }

        private async void ViewMember_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ViewMemberPage");
        }
        private async void Logout_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//LoginPage");
        }

        private async void ViewManager_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminAuthPage("ViewManager"));
        }

        private async void Payment_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//PaymentPage");
        }

        private async void ViewPayment_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ViewPaymentPage");
        }


        private async void WorkoutPlan_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//WorkoutPlanPage");
        }

        private async void ViewWorkoutPlan_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ViewWorkoutPlanPage");
        }



    }
}
