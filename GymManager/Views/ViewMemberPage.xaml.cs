using GymManager.ViewModels;
using GymManager.Models;

namespace GymManager.Views;

public partial class ViewMemberPage : ContentPage
{
    private List<Member> _allMembers; // danh sách gốc

    public ViewMemberPage()
    {
        InitializeComponent();
        BindingContext = new ViewMemberViewModel();

        // Lưu danh sách gốc khi LoadMembers hoàn tất
        Loaded += ViewMemberPage_Loaded;
    }

    private void ViewMemberPage_Loaded(object sender, EventArgs e)
    {
        var vm = (ViewMemberViewModel)BindingContext;
        _allMembers = vm.Members.ToList();  // Không còn null
    }

    // SEARCH
    private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        var vm = (ViewMemberViewModel)BindingContext;
        string keyword = e.NewTextValue?.ToLower() ?? "";

        vm.Members.Clear();

        var filtered = _allMembers.Where(x =>
               x.Name.ToLower().Contains(keyword)
            || x.Phone.ToLower().Contains(keyword)
            || x.Gender.ToLower().Contains(keyword)
        );

        foreach (var item in filtered)
            vm.Members.Add(item);
    }
    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//HomePage");
    }
}
