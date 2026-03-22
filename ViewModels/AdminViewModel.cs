using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PApp.Models;
using Microsoft.Maui.Media; // for MediaPicker

namespace PApp.ViewModels
{
    public partial class AdminViewModel : ObservableObject
    {
        private readonly AdminService _adminService;

        public AdminViewModel(AdminService adminService)
        {
            _adminService = adminService;
            Limit = 50;
        }

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _role;

        [ObservableProperty]
        private string _errorMessage;

        [ObservableProperty]
        private int _limit = 100;

        [ObservableProperty]
        private int? _filterUserId;

        [ObservableProperty]
        private string _filterAction;

        [ObservableProperty]
        private bool? _filterSuccess;

        [ObservableProperty]
        private string _statusMessage;

        [ObservableProperty]
        private double _latitude;

        [ObservableProperty]
        private double _longitude;

        [ObservableProperty]
        private ObservableCollection<AdminLog> _logs = new ObservableCollection<AdminLog>();

        // New photo-related properties
        [ObservableProperty]
        private FileResult? studentPhoto;

        [ObservableProperty]
        private ImageSource? photoPreview;

        [ObservableProperty]
        private bool isStudentRole;

        [ObservableProperty]
        private bool hasPhoto;

        [ObservableProperty]
        private ObservableCollection<PendingOutpass> pendingOutpasses = new();

        [ObservableProperty]
        private ObservableCollection<Complaint> pendingComplaints = new();

        [ObservableProperty]
        private Complaint? selectedComplaint;

        //[ObservableProperty]
        //private string replyText = string.Empty;

        [ObservableProperty]
        private string complaintsStatusMessage = "Pending complaints will appear here.";

        // Role change handler (auto-update visibility)
        partial void OnRoleChanged(string? value)
        {
            IsStudentRole = string.Equals(value, "student", StringComparison.OrdinalIgnoreCase);
            if (!IsStudentRole)
            {
                StudentPhoto = null;
                PhotoPreview = null;
                HasPhoto = false;
            }
        }

        [RelayCommand]
        public async Task CreateUser()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Username and password cannot be empty.";
                return;
            }

            if (IsStudentRole && !HasPhoto)
            {
                ErrorMessage = "Photo is required for students.";
                return;
            }

            try
            {
                AdminCreateResponse? response;

                if (IsStudentRole && HasPhoto)
                {
                    // Call multipart method in service
                    response = await _adminService.CreateStudentWithPhotoAsync(Name , Password , Username , Username , StudentPhoto);
                }
                else
                {
                    // Use existing JSON method
                    response = await _adminService.CreateUserAsync(Name, Password, Role, Username);
                }

                if (response == null)
                {
                    ErrorMessage = "User Creation Failed";
                    return;
                }

                // Clear fields on success
                Username = string.Empty;
                Password = string.Empty;
                StudentPhoto = null;
                PhotoPreview = null;
                HasPhoto = false;

                ErrorMessage = $"{response.message} with user id {response.user_id}";
                if (IsStudentRole)
                    ErrorMessage += " (face enrolled)";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task PickStudentPhoto()
        {
            if (!IsStudentRole) return;

            try
            {
                var result = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select Student Photo from Gallery"
                });

                if (result != null)
                {
                    StudentPhoto = result;
                    HasPhoto = true;

                    var stream = await result.OpenReadAsync();
                    PhotoPreview = ImageSource.FromStream(() => stream);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to pick photo: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task LoadLogs()
        {
            // Your existing code - unchanged
            try
            {
                StatusMessage = "Loading logs...";
                Logs.Clear();

                var result = await _adminService.GetLogsAsync(
                    limit: Limit,
                    userId: FilterUserId,
                    action: string.IsNullOrWhiteSpace(FilterAction) ? null : FilterAction,
                    success: FilterSuccess
                );

                var logs = result?.Logs;
                if (logs == null || logs.Count == 0)
                {
                    StatusMessage = "No logs found.";
                    return;
                }

                foreach (var log in logs)
                    Logs.Add(log);

                StatusMessage = $"Loaded {Logs.Count} log entries.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading logs: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task SetLocationAsync()
        {
            // Your existing code - unchanged
            try
            {
                StatusMessage = "Updating location...";

                var result = await _adminService.SetLocationAsync(Latitude, Longitude);

                if (result == null)
                {
                    StatusMessage = "Failed to update location.";
                    return;
                }

                StatusMessage = $"Location set to ({result.Latitude}, {result.Longitude}) at {result.UpdatedAt}.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }


        [RelayCommand]
        private async Task LoadPendingOutpasses()
        {
            try
            {
                var result = await _adminService.GetPendingOutpassesAsync();
                if (result == null)
                {
                    StatusMessage = "Failed to load pending outpasses.";
                    return;
                }

                PendingOutpasses.Clear();
                foreach (var p in result)
                    PendingOutpasses.Add(p);

                StatusMessage = $"Loaded {PendingOutpasses.Count} pending outpasses.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task ApproveOutpass(PendingOutpass outpass)
        {
            await ActionOutpassInternal(outpass, "approve");
        }

        [RelayCommand]
        private async Task RejectOutpass(PendingOutpass outpass)
        {
            await ActionOutpassInternal(outpass, "reject");
        }

        private async Task ActionOutpassInternal(PendingOutpass outpass, string action)
        {
            try
            {
                var message = await _adminService.ApproveOrRejectOutpassAsync(outpass.id, action, null);

                if (!string.IsNullOrEmpty(message))
                {
                    StatusMessage = message;
                    PendingOutpasses.Remove(outpass);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task LoadPendingComplaints()
        {
            try
            {
                ComplaintsStatusMessage = "Loading...";

                var result = await _adminService.GetPendingComplaintsAsync();

                if (result == null)
                {
                    ComplaintsStatusMessage = "Failed to load pending complaints.";
                    return;
                }

                PendingComplaints.Clear();
                foreach (var c in result)
                    PendingComplaints.Add(c);


                ComplaintsStatusMessage = result.Count == 0 ? "No pending complaints." : $"Loaded {result.Count} pending complaints.";
            }
            catch (Exception ex)
            {
                ComplaintsStatusMessage = $"Error: {ex.Message}";
            }
        }


        [RelayCommand]
        private async Task ReplyToComplaint(Complaint complaint)
        {
            if (string.IsNullOrWhiteSpace(complaint.admin_reply))
            {
                ComplaintsStatusMessage = "Please enter a reply before sending.";
                return;
            }

            try
            {
                var message = await _adminService.ReplyToComplaintAsync(complaint.id, complaint.admin_reply);

                if (message != null)
                {
                    ComplaintsStatusMessage = message;
                    PendingComplaints.Remove(complaint);
                }
            }
            catch (Exception ex)
            {
                ComplaintsStatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        private void SelectComplaint(Complaint complaint)
        {
            SelectedComplaint = complaint;
        }

        [RelayCommand]
        public async Task Logout()
        {
            // Your existing code - unchanged
            SecureStorage.Remove("auth_token");
            await Shell.Current.GoToAsync("LoginPage");
        }
    }
}