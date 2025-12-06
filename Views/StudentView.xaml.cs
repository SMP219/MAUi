using PApp.ViewModels;
using ZXing.Net.Maui;


namespace PApp.Views;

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

        bool allowed = await Vm.CheckLocation();  // Your logic

        Vm.StatusMessage = allowed
            ? "You are in the allowed area."
            : "You are not in the allowed area.";

        if (!allowed)
        {
            cameraView.IsVisible = false;
            cameraView.IsDetecting = false;
            return;
        }

        // Request camera permission only if inside location
        var cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();

        if (cameraStatus != PermissionStatus.Granted)
        {
            await DisplayAlert("Camera Permission",
                "Camera access is required to scan the QR code.",
                "OK");
            return;
        }

        // Camera ON (safe)
        cameraView.IsVisible = true;
        cameraView.IsDetecting = true;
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

        await Vm.MarkAttendanceCommand.ExecuteAsync(null);
    }
}