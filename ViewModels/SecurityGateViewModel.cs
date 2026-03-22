using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Models;
using PApp.Services;
using System;
using System.Threading.Tasks;
using Microsoft.Maui.Media;

namespace PApp.ViewModels
{
    public partial class SecurityGateViewModel : ObservableObject
    {
        private readonly AdminService _adminService;

        [ObservableProperty]
        private string statusMessage = "Ready to scan student face";

        [ObservableProperty]
        private bool isSuccess;

        public SecurityGateViewModel(AdminService adminService)
        {
            _adminService = adminService;
        }

        [RelayCommand]
        private async Task ScanStudentFace()
        {
            try
            {
                StatusMessage = "Opening camera...";
                IsSuccess = false;

                var photo = await MediaPicker.Default.CapturePhotoAsync(new MediaPickerOptions
                {
                    Title = "Scan Student Face"
                });

                if (photo == null)
                {
                    StatusMessage = "Scan canceled.";
                    return;
                }

                StatusMessage = "Verifying face...";

                var result = await _adminService.VerifyOutpassAsync(photo);

                if (result == null || !result.success)
                {
                    StatusMessage = result?.message ?? "Verification failed. Try again.";
                    IsSuccess = false;
                    return;
                }

                StatusMessage = result.message;
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
                IsSuccess = false;
            }
        }

        [RelayCommand]
        private async Task Logout()
        {
            SecureStorage.Remove("auth_token");
            await Shell.Current.GoToAsync("LoginPage");
        }
    }
}