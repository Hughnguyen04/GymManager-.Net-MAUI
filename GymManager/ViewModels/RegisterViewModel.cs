using GymManager.ViewModels;
using GymManager.Models;
using GymManager.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GymManager.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly DatabaseService _db;

        public string Username { get; set; }
        public string Password { get; set; }

        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            _db = new DatabaseService();
            RegisterCommand = new Command(async () => await Register());
        }

        private async Task Register()
        {
            var existing = await _db.GetUserByUsername(Username);

            if (existing != null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Username đã tồn tại!", "OK");
                return;
            }

            await _db.AddUser(new User
            {
                Username = Username,
                Password = Password
            });

            await Application.Current.MainPage.DisplayAlert("Success", "Đăng ký thành công!", "OK");

            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
