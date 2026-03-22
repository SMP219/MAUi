using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Media;
using PApp.Models;
using PApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Timers;
using ZXing.Net.Maui;

namespace PApp.ViewModels
{
    public partial class StudentViewModel : ObservableObject
    {
        private readonly StudentService _studentService;
        private readonly LocationService _locationService;

        [ObservableProperty]
        private string _code = string.Empty;

        [ObservableProperty]
        private string _statusMessage = "Checking location...";

        [ObservableProperty]
        private string _markedAt = string.Empty;

        [ObservableProperty]
        private bool _isInLocation;

        [ObservableProperty]
        private bool _faceVerified;

        [ObservableProperty]
        private bool _qrScannerActive;  // controls whether camera is visible/detecting

        [ObservableProperty]
        private int _qrCountdownSeconds = 30;

        private System.Timers.Timer? qrTimer;

        [ObservableProperty]
        private string complaintTitle = string.Empty;

        [ObservableProperty]
        private string complaintDescription = string.Empty;

        [ObservableProperty]
        private string complaintStatusMessage = "Submit a new complaint below";

        public ObservableCollection<Complaint> MyComplaints { get; } = new();


        public StudentViewModel(StudentService studentService, LocationService locationService)
        {
            _studentService = studentService;
            _locationService = locationService;
        }

        public async Task Initialize()
        {
            await CheckLocationAndSetup();
        }

        private async Task CheckLocationAndSetup()
        {
            IsInLocation = await CheckLocation();
            if (IsInLocation)
            {
                StatusMessage = "You are in the allowed area. Verify your face to open QR scanner.";
            }
            else
            {
                StatusMessage = "You are not in the allowed location. Attendance disabled.";
            }

            FaceVerified = false;
            QrScannerActive = false;
            qrTimer?.Stop();
        }

        public async Task<bool> CheckLocation()
        {
            // Your original location check method - unchanged
            double distanceKm = -1;

            try
            {
                var allowed = await _studentService.GetAllowedLocationAsync();
                if (allowed == null)
                {
                    StatusMessage = "Allowed location is not set yet.";
                    return false;
                }

                var allowedLocation = new Location(allowed.Latitude, allowed.Longitude);

                Location current = await _locationService.GetCurrentLocation();
                if (current == null)
                {
                    StatusMessage = "Unable to get your current location.";
                    return false;
                }

                distanceKm = Location.CalculateDistance(allowedLocation, current, DistanceUnits.Kilometers);
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                return false;
            }

            bool isInside = distanceKm >= 0.0 && distanceKm <= 0.1;

            if (!isInside)
                StatusMessage = "You are not within the allowed location.";

            return isInside;
        }

        [RelayCommand]
        private async Task VerifyFace()
        {
            if (!IsInLocation) return;

            try
            {
                StatusMessage = "Taking selfie...";

                var photo = await MediaPicker.Default.CapturePhotoAsync(new MediaPickerOptions
                {
                    Title = "Verify Your Face"
                });

                if (photo == null)
                {
                    StatusMessage = "Selfie canceled. Try again.";
                    return;
                }

                var result = await _studentService.VerifyFaceAsync(photo);

                if (result == null || !result.success)
                {
                    StatusMessage = result?.message ?? "Face verification failed. Try again.";
                    return;
                }

                FaceVerified = true;
                StartQrCountdown();  // auto-opens scanner + timer

                StatusMessage = $"Face verified! QR scanner active ({QrCountdownSeconds} seconds remaining). Confidence: {result.confidence:P0}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error during face verification: {ex.Message}";
            }
        }

        private void StartQrCountdown()
        {
            // Stop and clean up any existing timer
            qrTimer?.Stop();
            qrTimer?.Dispose();
            qrTimer = null;

            qrTimer = new System.Timers.Timer(1000);
            int remaining = 30;

            qrTimer.Elapsed += (s, e) =>
            {
                remaining--;
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    QrCountdownSeconds = remaining;
                    if (remaining <= 0)
                    {
                        qrTimer?.Stop();
                        qrTimer = null;
                        QrScannerActive = false;
                        StatusMessage = "QR scan time expired. Verify face again.";
                    }
                });
            };

            qrTimer.AutoReset = true;
            qrTimer.Start();

            // Reset UI and open scanner immediately
            QrCountdownSeconds = 30;
            QrScannerActive = true;
        }

        public void StopQrTimer()
        {
            qrTimer?.Stop();
            qrTimer?.Dispose();
            qrTimer = null;
        }

        // Called from xaml.cs CameraView_BarcodeDetected
        public async Task MarkAttendanceFromScanAsync()
        {
            if (string.IsNullOrWhiteSpace(Code))
            {
                StatusMessage = "No QR code value.";
                return;
            }

            try
            {
                StatusMessage = "Marking attendance...";

                var result = await _studentService.MarkAttendanceAsync(Code);

                if (result == null)
                {
                    StatusMessage = "Failed to mark attendance.";
                    return;
                }

                StatusMessage = result.Message;
                MarkedAt = result.Marked_At ?? string.Empty;

                // Close scanner after success
                QrScannerActive = false;
                qrTimer?.Stop();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task GoToAttendanceSummary()
        {
            await Shell.Current.GoToAsync("AttendanceSummary");
        }

        [RelayCommand]
        private async Task GoToOutpassRequest()
        {
            await Shell.Current.GoToAsync("OutpassRequestPage");
        }

        [RelayCommand]
        private async Task SubmitComplaint()
        {
            if (string.IsNullOrWhiteSpace(ComplaintTitle) || string.IsNullOrWhiteSpace(ComplaintDescription))
            {
                ComplaintStatusMessage = "Title and description are required.";
                return;
            }

            try
            {
                ComplaintStatusMessage = "Submitting complaint...";

                var request = new ComplaintRequest
                {
                    title = ComplaintTitle,
                    description = ComplaintDescription
                };

                var response = await _studentService.SubmitComplaintAsync(request);

                if (response == null)
                {
                    ComplaintStatusMessage = "Failed to submit complaint.";
                    return;
                }

                ComplaintStatusMessage = response.message;
                ComplaintTitle = string.Empty;
                ComplaintDescription = string.Empty;

                // Refresh the list after submit
                await LoadMyComplaints();
            }
            catch (Exception ex)
            {
                ComplaintStatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task LoadMyComplaints()
        {
            try
            {
                var result = await _studentService.GetMyComplaintsAsync();

                if (result == null)
                {
                    ComplaintStatusMessage = "Failed to load complaints.";
                    return;
                }

                MyComplaints.Clear();
                foreach (var c in result)
                    MyComplaints.Add(c);

                ComplaintStatusMessage = result.Count == 0 ? "No complaints found." : $"Loaded {result.Count} complaints.";
            }
            catch (Exception ex)
            {
                ComplaintStatusMessage = $"Error loading complaints: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task Logout()
        {
            SecureStorage.Remove("auth_token");
            await Shell.Current.GoToAsync("LoginPage");
        }
    }
}