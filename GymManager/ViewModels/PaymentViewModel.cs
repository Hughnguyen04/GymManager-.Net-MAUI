using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;

namespace GymManager.ViewModels
{
    public class PaymentViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService = new DatabaseService();

        public ObservableCollection<Member> Members { get; set; } = new();

        // ─────────── SEARCH FIELDS ───────────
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

        // ─────────── SELECTED MEMBER ───────────
        private Member _selectedMember;
        public Member SelectedMember
        {
            get => _selectedMember;
            set => SetProperty(ref _selectedMember, value);
        }

        // Hiện/ẩn Frame thông tin
        private bool _isMemberFound;
        public bool IsMemberFound
        {
            get => _isMemberFound;
            set => SetProperty(ref _isMemberFound, value);
        }

        // ─────────── PAYMENT FIELDS ───────────
        private string _payAmount;
        public string PayAmount
        {
            get => _payAmount;
            set => SetProperty(ref _payAmount, value);
        }

        private DateTime _payDate = DateTime.Now;
        public DateTime PayDate
        {
            get => _payDate;
            set => SetProperty(ref _payDate, value);
        }

        // COMMANDS
        public ICommand SearchCommand { get; }
        public ICommand PaymentCommand { get; }

        public PaymentViewModel()
        {
            SearchCommand = new Command(OnSearch);
            PaymentCommand = new Command(OnPayment);

            LoadMembers();
        }

        private async void LoadMembers()
        {
            var list = await _dbService.GetMembers();
            Members.Clear();
            foreach (var m in list)
                Members.Add(m);
        }

        // ─────────── SEARCH MEMBER ───────────
        private void OnSearch()
        {
            SelectedMember = Members.FirstOrDefault(m =>
                (string.IsNullOrEmpty(SearchName) || m.Name.Contains(SearchName, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(SearchPhone) || m.Phone == SearchPhone)
            );

            IsMemberFound = SelectedMember != null;

            if (!IsMemberFound)
                Application.Current.MainPage.DisplayAlert("Không tìm thấy", "Không có thành viên phù hợp!", "OK");
        }

        // ─────────── PAYMENT LOGIC ───────────
        private async void OnPayment()
        {
            if (SelectedMember == null)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Bạn chưa chọn thành viên!", "OK");
                return;
            }

            if (string.IsNullOrEmpty(PayAmount))
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng nhập số tiền!", "OK");
                return;
            }

            // Lưu vào lịch sử Payment (nếu bạn có bảng PaymentTbl)
            await _dbService.AddPayment(new Payment
            {
                MemberId = SelectedMember.Id,
                Amount = int.Parse(PayAmount),
                PayDate = PayDate
            });

            await Application.Current.MainPage.DisplayAlert(
                "Thanh Toán Thành Công",
                $"Tên: {SelectedMember.Name}\n" +
                $"Số tiền: {PayAmount} VNĐ\n" +
                $"Ngày: {PayDate:dd/MM/yyyy}",
                "OK"
            );

            PayAmount = "";
        }
    }
}
