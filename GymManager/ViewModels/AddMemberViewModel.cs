using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;
using Microsoft.Maui.Controls;

namespace GymManager.ViewModels
{
    public class AddMemberViewModel
    {
        private DatabaseService _dbService = new DatabaseService();

        public string Name { get; set; }
        public string Phone { get; set; }

        // Gender chỉ có 2 lựa chọn
        public ObservableCollection<string> Genders { get; } = new ObservableCollection<string> { "Nam", "Nữ" };
        public string SelectedGender { get; set; }

        public DateTime DOB { get; set; } = DateTime.Today;

        public decimal Amount { get; set; }

        // Timing cụ thể
        public ObservableCollection<string> Timings { get; } = new ObservableCollection<string>
        {
            "Ca Sáng: 05:30 - 12:00",
            "Ca Chiều: 12:00 - 17:00",
            "Ca Tối: 17:00-22:00",
            "Ca Ngày: 05:30-22:00"
        };
        public string SelectedTiming { get; set; }

        public ICommand AddCommand { get; }

        public AddMemberViewModel()
        {
            AddCommand = new Command(async () =>
            {
                if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone)
                    || string.IsNullOrWhiteSpace(SelectedGender) || string.IsNullOrWhiteSpace(SelectedTiming))
                {
                    await Application.Current.MainPage.DisplayAlert("Error", "Vui lòng nhập đầy đủ thông tin", "OK");
                    return;
                }

                Member m = new Member
                {
                    Name = Name,
                    Phone = Phone,
                    Gender = SelectedGender,
                    DOB = DOB,
                    Amount = Amount,
                    Timing = SelectedTiming
                };

                await _dbService.AddMember(m);
                await Application.Current.MainPage.DisplayAlert("Success", "Thêm thành viên thành công", "OK");

                // Reset form
                Name = Phone = string.Empty;
                SelectedGender = null;
                SelectedTiming = null;
                DOB = DateTime.Today;
                Amount = 0;

                // Notify UI
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(Phone));
                OnPropertyChanged(nameof(SelectedGender));
                OnPropertyChanged(nameof(SelectedTiming));
                OnPropertyChanged(nameof(DOB));
                OnPropertyChanged(nameof(Amount));
            });
        }

        // INotifyPropertyChanged để UI cập nhật
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
    }
}
