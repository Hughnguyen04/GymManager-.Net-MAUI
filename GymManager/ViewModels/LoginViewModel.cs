using GymManager.Services;
using GymManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GymManager.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        public string Username { get; set; }
        public string Password { get; set; }

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _db = new DatabaseService();
            LoginCommand = new Command(async () => await Login());
        }

        private async Task Login()
        {
            var user = await _db.GetUser(Username, Password);

            if (user != null)
            {
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Sai tài khoản hoặc mật khẩu", "OK");
            }
        }
    }
}
