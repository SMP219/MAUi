using PApp.Models;
using PApp.ViewModels;

namespace PApp.Views
{
    public partial class AdminView : ContentPage
    {
        private AdminViewModel Vm => BindingContext as AdminViewModel;

        public AdminView(AdminViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private void OnReplyTextChanged(object sender, TextChangedEventArgs e)
        {
            if (Vm == null) return;  // safety

            if (sender is Editor editor && editor.BindingContext is Complaint complaint)
            {
                Vm.SelectedComplaint = complaint;
            }
        }
    }
}