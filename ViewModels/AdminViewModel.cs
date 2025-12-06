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
        private ObservableCollection<AdminLog> _logs
            = new ObservableCollection<AdminLog>();

        [RelayCommand]
        public async Task CreateUser()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Username and password cannot be empty.";
                return;
            }
            try
            {
                var response = await _adminService.CreateUserAsync(Name , Password , Role , Username);

                if (response == null)
                {
                    ErrorMessage = "User Creation Failed ";
                    return;
                }

                Username = string.Empty;
                Password = string.Empty;

                ErrorMessage = response.message + "with user id" + response.user_id;
            } 
            catch (Exception ex)
            {
                ErrorMessage = $"Error: {ex.Message}";
            }

        }

        [RelayCommand]
        public async Task LoadLogs()
        {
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
        public async Task Logout()
        {
            // Remove stored auth token (and anything else you want to clear)
            SecureStorage.Remove("auth_token");

            // TODO: adjust this route to your actual login/main page route
            await Shell.Current.GoToAsync("LoginPage");
        }

    }
}
