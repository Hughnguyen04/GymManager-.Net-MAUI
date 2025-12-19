using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;
using GymManager.Models;
using GymManager.Services;

namespace GymManager.ViewModels
{
    public class ViewPaymentViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService = new DatabaseService();

        public ObservableCollection<PaymentDisplay> Payments { get; set; } = new();

        private string _searchName;
        public string SearchName
        {
            get => _searchName;
            set => SetProperty(ref _searchName, value);
        }

        public ICommand SearchCommand { get; }
        public ICommand LoadCommand { get; }

        public ViewPaymentViewModel()
        {
            SearchCommand = new Command(OnSearch);
            LoadCommand = new Command(LoadPayments);

            LoadPayments();
        }

        // ───────────────────────────────────────────
        // LOAD TẤT CẢ PAYMENT
        // ───────────────────────────────────────────
        private async void LoadPayments()
        {
            Payments.Clear();

            var memberList = await _dbService.GetMembers();    // load tất cả member
            var paymentList = await _dbService.GetPayments();  // load tất cả payment

            foreach (var p in paymentList)
            {
                var member = memberList.FirstOrDefault(m => m.Id == p.MemberId);
                if (member == null) continue;

                Payments.Add(new PaymentDisplay
                {
                    MemberName = member.Name,
                    Phone = member.Phone,
                    Amount = p.Amount,
                    PayDate = p.PayDate.ToString("dd/MM/yyyy")
                });
            }
        }

        // ───────────────────────────────────────────
        // TÌM KIẾM THEO TÊN
        // ───────────────────────────────────────────
        private async void OnSearch()
        {
            Payments.Clear();

            var members = await _dbService.GetMembers();
            var payments = await _dbService.GetPayments();

            // tìm member theo tên
            var filterMembers = members
                .Where(m => string.IsNullOrEmpty(SearchName) ||
                            m.Name.Contains(SearchName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var member in filterMembers)
            {
                var memberPayments = payments.Where(p => p.MemberId == member.Id);

                foreach (var p in memberPayments)
                {
                    Payments.Add(new PaymentDisplay
                    {
                        MemberName = member.Name,
                        Phone = member.Phone,
                        Amount = p.Amount,
                        PayDate = p.PayDate.ToString("dd/MM/yyyy")
                    });
                }
            }
        }
    }

    // ───────────────────────────────────────────
    // CLASS DISPLAY CHO UI
    // ───────────────────────────────────────────
    public class PaymentDisplay
    {
        public string MemberName { get; set; }
        public string Phone { get; set; }
        public int Amount { get; set; }
        public string PayDate { get; set; }
    }
}
