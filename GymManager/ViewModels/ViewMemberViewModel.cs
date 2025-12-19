using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;

namespace GymManager.ViewModels
{
    public class ViewMemberViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService = new DatabaseService();

        public ObservableCollection<Member> Members { get; } = new ObservableCollection<Member>();

        public ICommand DeleteMemberCommand { get; }
        public ICommand UpdateMemberCommand { get; }

        public ViewMemberViewModel()
        {
            DeleteMemberCommand = new Command<Member>(async (m) => await DeleteMember(m));
            UpdateMemberCommand = new Command<Member>(async (m) => await UpdateMember(m));

            LoadMembers();
        }

        private async void LoadMembers()
        {
            var list = await _dbService.GetMembers();
            Members.Clear();
            foreach (var m in list)
                Members.Add(m);
        }

        // UPDATE FULL MEMBER
        private async Task UpdateMember(Member m)
        {
            if (m == null) return;

            string name = await Application.Current.MainPage.DisplayPromptAsync("Update", "Tên:", initialValue: m.Name);
            string phone = await Application.Current.MainPage.DisplayPromptAsync("Update", "SĐT:", initialValue: m.Phone);
            string gender = await Application.Current.MainPage.DisplayPromptAsync("Update", "Giới tính:", initialValue: m.Gender);
            string dobString = await Application.Current.MainPage.DisplayPromptAsync("Update", "Ngày sinh (dd/MM/yyyy):", initialValue: m.DOB.ToString("dd/MM/yyyy"));
            string amountString = await Application.Current.MainPage.DisplayPromptAsync("Update", "Gói (VNĐ):", initialValue: m.Amount.ToString());
            string timing = await Application.Current.MainPage.DisplayPromptAsync("Update", "Thời gian tập:", initialValue: m.Timing);

            if (!DateTime.TryParseExact(dobString, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dob))
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Ngày sinh không hợp lệ!", "OK");
                return;
            }

            decimal.TryParse(amountString, out decimal amount);

            // Lưu lại
            m.Name = name;
            m.Phone = phone;
            m.Gender = gender;
            m.DOB = dob;
            m.Amount = amount;
            m.Timing = timing;

            await _dbService.UpdateMember(m);
            LoadMembers();
        }

        private async Task DeleteMember(Member m)
        {
            if (m == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert("Xác nhận", $"Xóa {m.Name}?", "Yes", "No");
            if (!confirm) return;

            await _dbService.DeleteMember(m);
            Members.Remove(m);
        }
    }
}
