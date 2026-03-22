using PApp.ViewModels;

namespace PApp.Views
{
    public partial class SecurityGateView : ContentPage
    {
        private SecurityGateViewModel Vm => BindingContext as SecurityGateViewModel;

        public SecurityGateView(SecurityGateViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (Vm == null) return;

            Vm.StatusMessage = "Ready to scan student face";
            Vm.IsSuccess = false;
        }
    }
}