using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;

namespace GymManager.ViewModels
{
    public class ViewWorkoutPlanViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService = new DatabaseService();

        public ObservableCollection<WorkoutPlan> WorkoutPlans { get; set; } = new();
        public ObservableCollection<WorkoutPlan> FilteredWorkoutPlans { get; set; } = new();

        // SEARCH FIELDS
        private string _searchMemberName;
        public string SearchMemberName
        {
            get => _searchMemberName;
            set
            {
                if (SetProperty(ref _searchMemberName, value))
                    ApplyFilter();
            }
        }

        private string _searchPlanName;
        public string SearchPlanName
        {
            get => _searchPlanName;
            set
            {
                if (SetProperty(ref _searchPlanName, value))
                    ApplyFilter();
            }
        }

        // COMMANDS
        public ICommand LoadCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand UpdateCommand { get; }

        public ViewWorkoutPlanViewModel()
        {
            LoadCommand = new Command(async () => await LoadWorkoutPlans());

            // DELETE COMMAND NHẬN PARAMETER
            DeleteCommand = new Command<WorkoutPlan>(async (plan) => await DeleteWorkoutPlan(plan));

            // UPDATE COMMAND NHẬN PARAMETER
            UpdateCommand = new Command<WorkoutPlan>(async (plan) => await UpdateWorkoutPlan(plan));

            Task.Run(async () => await LoadWorkoutPlans());
        }

        // LOAD DATA
        private async Task LoadWorkoutPlans()
        {
            var list = await _dbService.GetWorkoutPlans();

            WorkoutPlans.Clear();
            FilteredWorkoutPlans.Clear();

            foreach (var p in list)
            {
                WorkoutPlans.Add(p);
                FilteredWorkoutPlans.Add(p);
            }
        }

        // FILTER LIST
        private void ApplyFilter()
        {
            FilteredWorkoutPlans.Clear();

            var filtered = WorkoutPlans.Where(p =>
                (string.IsNullOrWhiteSpace(SearchMemberName) ||
                 p.MemberName.Contains(SearchMemberName, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(SearchPlanName) ||
                 p.PlanName.Contains(SearchPlanName, StringComparison.OrdinalIgnoreCase))
            );

            foreach (var item in filtered)
                FilteredWorkoutPlans.Add(item);
        }

        // UPDATE WORKOUT PLAN
        private async Task UpdateWorkoutPlan(WorkoutPlan plan)
        {
            if (plan == null)
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", "Không có giáo án để cập nhật!", "OK");
                return;
            }

            string newPlanName = await App.Current.MainPage.DisplayPromptAsync(
                "Cập nhật giáo án", "Tên giáo án mới:", initialValue: plan.PlanName);

            string newDesc = await App.Current.MainPage.DisplayPromptAsync(
                "Cập nhật mô tả", "Mô tả mới:", initialValue: plan.Description);

            string newDuration = await App.Current.MainPage.DisplayPromptAsync(
                "Cập nhật thời lượng", "Thời lượng (phút):", initialValue: plan.Duration);

            if (string.IsNullOrWhiteSpace(newPlanName) || string.IsNullOrWhiteSpace(newDuration))
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", "Không được để trống!", "OK");
                return;
            }

            plan.PlanName = newPlanName;
            plan.Description = newDesc;
            plan.Duration = newDuration;

            await _dbService.UpdateWorkoutPlan(plan);

            await App.Current.MainPage.DisplayAlert("Thành công", "Đã cập nhật giáo án!", "OK");

            await LoadWorkoutPlans();
        }

        // DELETE WORKOUT PLAN — NHẬN PARAMETER
        private async Task DeleteWorkoutPlan(WorkoutPlan plan)
        {
            if (plan == null)
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", "Không có giáo án để xóa!", "OK");
                return;
            }

            bool confirm = await App.Current.MainPage.DisplayAlert(
                "Xác nhận",
                $"Bạn có chắc muốn xóa giáo án của: {plan.MemberName}?",
                "Xóa", "Hủy"
            );

            if (!confirm) return;

            await _dbService.DeleteWorkoutPlan(plan.Id);

            WorkoutPlans.Remove(plan);
            FilteredWorkoutPlans.Remove(plan);

            await App.Current.MainPage.DisplayAlert("Đã xóa", "Xóa giáo án thành công!", "OK");
        }
    }
}
