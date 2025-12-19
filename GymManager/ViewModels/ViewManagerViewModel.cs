using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;
using Microsoft.Maui.Controls;

namespace GymManager.ViewModels
{
    public class ViewManagerViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService = new DatabaseService();

        public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        public ICommand DeleteUserCommand { get; }
        public ICommand UpdateUserCommand { get; }

        public ViewManagerViewModel()
        {
            DeleteUserCommand = new Command<User>(async (user) => await DeleteUser(user));
            UpdateUserCommand = new Command<User>(async (user) => await UpdateUser(user));

            LoadUsers();
        }

        private async void LoadUsers()
        {
            var list = await _dbService.GetAllUsers();
            Users.Clear();
            foreach (var user in list)
            {
                Users.Add(user);
            }
        }

        private async Task DeleteUser(User user)
        {
            if (user == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert("Confirm", $"Bạn có chắc muốn xóa {user.Username}?", "Yes", "No");
            if (confirm)
            {
                await _dbService.DeleteUser(user); // Cần thêm DeleteUser vào DatabaseService
                Users.Remove(user);
            }
        }

        private async Task UpdateUser(User user)
        {
            if (user == null) return;

            string newPassword = await Application.Current.MainPage.DisplayPromptAsync("Update Password", $"Nhập mật khẩu mới cho {user.Username}");
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                user.Password = newPassword;
                await _dbService.UpdateUser(user); // Cần thêm UpdateUser vào DatabaseService
                LoadUsers(); // reload
            }
        }
    }
}
