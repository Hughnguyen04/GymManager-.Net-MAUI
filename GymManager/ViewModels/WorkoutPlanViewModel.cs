using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;

namespace GymManager.ViewModels
{
    public class WorkoutPlanViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService = new DatabaseService();

        public ObservableCollection<Member> Members { get; set; } = new();
        public ObservableCollection<WorkoutPlan> WorkoutPlans { get; set; } = new();

        // =============================
        // SEARCH FIELDS
        // =============================

        private string _searchName;
        public string SearchName
        {
            get => _searchName;
            set => SetProperty(ref _searchName, value);
        }

        private string _searchPhone;
        public string SearchPhone
        {
            get => _searchPhone;
            set => SetProperty(ref _searchPhone, value);
        }

        private Member _selectedMember;
        public Member SelectedMember
        {
            get => _selectedMember;
            set => SetProperty(ref _selectedMember, value);
        }

        private bool _isMemberFound;
        public bool IsMemberFound
        {
            get => _isMemberFound;
            set => SetProperty(ref _isMemberFound, value);
        }

        // =============================
        // PLAN FIELDS
        // =============================

        private string _planName;
        public string PlanName
        {
            get => _planName;
            set => SetProperty(ref _planName, value);
        }

        private string _description;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private string _duration;
        public string Duration
        {
            get => _duration;
            set => SetProperty(ref _duration, value);
        }

        // =============================
        // COMMANDS
        // =============================
        public ICommand SearchCommand { get; }
        public ICommand AddPlanCommand { get; }

        public WorkoutPlanViewModel()
        {
            SearchCommand = new Command(OnSearch);
            AddPlanCommand = new Command(OnAddPlan);

            LoadMembers();
        }

        // =============================
        // LOAD MEMBERS
        // =============================
        private async void LoadMembers()
        {
            var list = await _dbService.GetMembers();
            Members.Clear();

            foreach (var m in list)
                Members.Add(m);
        }

        // =============================
        // SEARCH MEMBER
        // =============================
        private async void OnSearch()
        {
            SelectedMember = Members.FirstOrDefault(m =>
                (string.IsNullOrWhiteSpace(SearchName) ||
                 m.Name.Contains(SearchName, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(SearchPhone) ||
                 m.Phone.Contains(SearchPhone))
            );

            IsMemberFound = SelectedMember != null;

            if (!IsMemberFound)
                await App.Current.MainPage.DisplayAlert("Không tìm thấy", "Không có thành viên phù hợp!", "OK");
        }

        // =============================
        // ADD WORKOUT PLAN
        // =============================
        private async void OnAddPlan()
        {
            if (!IsMemberFound || SelectedMember == null)
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng tìm thành viên trước!", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PlanName) || string.IsNullOrWhiteSpace(Duration))
            {
                await App.Current.MainPage.DisplayAlert("Thiếu dữ liệu", "Hãy nhập đủ thông tin!", "OK");
                return;
            }

            var newPlan = new WorkoutPlan
            {
                MemberId = SelectedMember.Id,
                PlanName = PlanName,
                Description = Description,
                Duration = Duration
            };

            await _dbService.AddWorkoutPlan(newPlan);

            await App.Current.MainPage.DisplayAlert(
                "Thành công!",
                $"Đã thêm giáo án cho {SelectedMember.Name}",
                "OK"
            );

            // Reset fields
            PlanName = "";
            Description = "";
            Duration = "";
        }
    }
}
