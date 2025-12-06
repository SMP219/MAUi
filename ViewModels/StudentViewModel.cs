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

namespace PApp.ViewModels
{
    public partial class StudentViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _code;

        [ObservableProperty]
        private string _statusMessage;

        [ObservableProperty]
        private string _markedAt;

        [ObservableProperty]
        private bool _isVisible;

        private readonly StudentService _studentService;
        private readonly LocationService _locationService;

        public StudentViewModel(StudentService studentService , LocationService locationService)
        {
            _studentService = studentService;
            _locationService = locationService;
        }

        [RelayCommand]
        public async Task MarkAttendance()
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
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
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


        [RelayCommand]
        public async Task Logout()
        {
            // Remove stored auth token (and anything else you want to clear)
            SecureStorage.Remove("auth_token");

            // TODO: adjust this route to your actual login/main page route
            await Shell.Current.GoToAsync("LoginPage");
        }


        public async Task InitializeScannerVisibility()
        {
            bool allowed = await CheckLocation();
            IsVisible = allowed;

            StatusMessage = allowed ?
                "You are in the allowed area." :
                "You are not in the allowed area.";
        }
    }

}
