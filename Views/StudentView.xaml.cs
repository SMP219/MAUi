using PApp.ViewModels;
using ZXing.Net.Maui;

namespace PApp.Views
{
    public partial class StudentView : ContentPage
    {
        private StudentViewModel Vm => BindingContext as StudentViewModel;

        public StudentView(StudentViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (Vm == null)
                return;

            // Initialize location and UI state
            await Vm.Initialize();

            // Camera is now fully controlled by ViewModel bindings
            // No manual IsVisible/IsDetecting here
        }

        protected override void OnDisappearing()
        {
            Vm?.StopQrTimer();  // stop timer to prevent leaks
            base.OnDisappearing();
        }

        private async void CameraView_BarcodeDetected(object sender, BarcodeDetectionEventArgs e)
        {
            var barcode = e.Results?.FirstOrDefault();
            if (barcode == null)
                return;

            Dispatcher.Dispatch(() =>
            {
                Vm.Code = barcode.Value;
            });

            // Mark attendance directly (your existing logic)
            await Vm.MarkAttendanceFromScanAsync();
        }
    }
}