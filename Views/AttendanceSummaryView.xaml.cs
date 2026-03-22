namespace PApp.Views;
using PApp.ViewModels;
public partial class AttendanceSummaryView : ContentPage
{
    public AttendanceSummaryView(AttendanceSummaryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // Load on appear
        vm.LoadAttendanceSummaryCommand.Execute(null);
    }
}