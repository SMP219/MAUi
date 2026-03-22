using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Models;
using PApp.Services;
using System;
using System.Threading.Tasks;
//using static Android.Telecom.Call;
//using static AndroidX.Camera.Core.Impl.CameraCaptureFailure;

namespace PApp.ViewModels
{
    public partial class OutpassRequestViewModel : ObservableObject
    {
        private readonly StudentService _studentService;

        [ObservableProperty]
        private string reason;

        [ObservableProperty]
        private string details;

        [ObservableProperty]
        private DateTime outTime = DateTime.Now;

        [ObservableProperty]
        private DateTime expectedReturnTime = DateTime.Now.AddHours(4);

        [ObservableProperty]
        private string errorMessage;

        [ObservableProperty]
        private string successMessage;

        public OutpassRequestViewModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        [RelayCommand]
        private async Task SubmitOutpass()
        {
            if (string.IsNullOrWhiteSpace(Reason))
            {
                ErrorMessage = "Reason is required.";
                return;
            }

            if (ExpectedReturnTime <= OutTime)
            {
                ErrorMessage = "Expected return time must be after out time.";
                return;
            }

            try
            {
                ErrorMessage = string.Empty;
                SuccessMessage = "Submitting request...";

                var request = new OutpassRequest
                {
                    reason = Reason,
                    details = Details,
                    out_time = OutTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                    expected_return_time = ExpectedReturnTime.ToString("yyyy-MM-ddTHH:mm:ss")
                };

                var response = await _studentService.RequestOutpassAsync(request);

                if (response == null)
                {
                    ErrorMessage = "Failed to submit outpass request.";
                    return;
                }

                SuccessMessage = response.message + " (ID: " + response.outpass_id + ")";
                ErrorMessage = string.Empty;

                // Optional: clear fields or navigate back
                Reason = string.Empty;
                Details = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
                SuccessMessage = string.Empty;
            }
        }
    }
}