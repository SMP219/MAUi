using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Models;
using PApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Maui.Media; // for MediaPicker
using Microsoft.Maui.Devices.Sensors; // for Location
using System.Timers; // for Timer (if not using DispatcherTimer)
using Microsoft.Maui.Dispatching;
//using MainThread = Microsoft.Maui.Dispatching.MainThread; // if needed


namespace PApp.ViewModels
{
    public partial class StudentViewModel : ObservableObject
    {
        private readonly StudentService _studentService;
        private readonly LocationService _locationService;

        [ObservableProperty]
        private string _code;

        [ObservableProperty]
        private string _statusMessage;

        [ObservableProperty]
        private string _markedAt;

        [ObservableProperty]
        private bool _isInLocation;

        [ObservableProperty]
        private bool _faceVerified;

        [ObservableProperty]
        private bool _qrScanEnabled;

        [ObservableProperty]
        private int _qrCountdownSeconds = 30;

        public StudentViewModel(StudentService studentService, LocationService locationService)
        {
            _studentService = studentService;
            _locationService = locationService;
        }

        public async Task<bool> CheckLocation()
        {
            double distanceKm = -1;

            try
            {
                // 1) Get allowed location from backend
                var allowed = await _studentService.GetAllowedLocationAsync();

                if (allowed == null)
                {
                    StatusMessage = "Allowed location is not set yet.";
                    return false;
                }

                var allowedLocation = new Location(allowed.Latitude, allowed.Longitude);

                // 2) Get current location from device
                Location current = await _locationService.GetCurrentLocation();

                if (current == null)
                {
                    StatusMessage = "Unable to get your current location.";
                    return false;
                }

                // 3) Calculate distance
                distanceKm = Location.CalculateDistance(allowedLocation, current, DistanceUnits.Kilometers);
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                return false;
            }

            bool isInside = distanceKm >= 0.0 && distanceKm <= 0.1; // 100m radius

            if (!isInside)
                StatusMessage = "You are not within the allowed location.";

            return isInside;
        }

        // Called from OnAppearing or Initialize
        public async Task Initialize()
        {
            await CheckLocationAndSetup();
        }

        private async Task CheckLocationAndSetup()
        {
            IsInLocation = await CheckLocation();
            if (IsInLocation)
            {
                StatusMessage = "You are in the allowed area. Verify face to enable QR scan.";
            }
            else
            {
                StatusMessage = "You are not in the allowed location. QR scan disabled.";
            }

            FaceVerified = false;
            QrScanEnabled = false;
        }

        [RelayCommand]
        private async Task VerifyFace()
        {
            if (!IsInLocation) return;

            try
            {
                StatusMessage = "Taking selfie for verification...";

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
                QrScanEnabled = true;
                StartQrCountdown();

                StatusMessage = $"Face verified successfully! Scan QR now ({QrCountdownSeconds} seconds remaining). Confidence: {result.confidence:P0}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error during face verification: {ex.Message}";
            }
        }

        private void StartQrCountdown()
        {
            // Timer (runs on background thread, update UI with MainThread)
            var timer = new System.Timers.Timer(1000);
            int remaining = QrCountdownSeconds;

            timer.Elapsed += (s, e) =>
            {
                remaining--;
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    QrCountdownSeconds = remaining;
                    if (remaining <= 0)
                    {
                        timer.Stop();
                        QrScanEnabled = false;
                        StatusMessage = "QR scan window expired. Verify face again.";
                    }
                });
            };

            timer.AutoReset = true;
            timer.Start();
        }

        [RelayCommand]
        private async Task ScanQr()
        {
            if (!QrScanEnabled) return;

            // Your existing ZXing scanner logic (from OnAppearing or separate page)
            // Example placeholder - replace with your actual scanner code
            StatusMessage = "Opening QR scanner...";

            // After successful scan, set Code and call MarkAttendance
            // await MarkAttendanceAsync(Code);
        }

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

                // Optional: disable QR after success
                QrScanEnabled = false;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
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