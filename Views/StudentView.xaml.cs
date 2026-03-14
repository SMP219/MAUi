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

            // Camera is controlled by ViewModel (only enabled after face success)
            cameraView.IsVisible = false;
            cameraView.IsDetecting = false;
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

            // Call the ViewModel method directly (no Command needed)
            await Vm.MarkAttendanceFromScanAsync();
        }
    }
}