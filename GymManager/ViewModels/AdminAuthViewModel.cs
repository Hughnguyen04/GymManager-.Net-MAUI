using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace GymManager.ViewModels
{
    public class AdminAuthViewModel : BaseViewModel
    {
        public string AdminKey { get; set; }
        public ICommand VerifyCommand { get; }

        private readonly INavigation _navigation;
        private readonly string _action;

        private const string REAL_ADMIN_KEY = "admin"; // Mã Admin thật

        public AdminAuthViewModel(INavigation navigation, string action)
        {
            _navigation = navigation;
            _action = action;

            VerifyCommand = new Command(async () => await VerifyAdmin());
        }

        private async Task VerifyAdmin()
        {
            if (AdminKey != REAL_ADMIN_KEY)
            {
                await Application.Current.MainPage.DisplayAlert("Sai mật khẩu", "Bạn không phải admin", "OK");
                return;
            }

            // Điều hướng đúng theo action
            if (_action == "Register")
            {
                await _navigation.PushAsync(new Views.RegisterPage());
            }
            else if (_action == "ViewManager")
            {
                await _navigation.PushAsync(new Views.ViewManagerPage());
            }

            await Application.Current.MainPage.DisplayAlert("Thành công", "Xác thực Admin thành công", "OK");
        }
    }
}
