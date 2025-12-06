using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Models;
using PApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace PApp.ViewModels
{
    public partial class FacultyViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _passcode;

        [ObservableProperty]
        private string _statusMessage;

        [ObservableProperty]
        private DateTime _selectedDate;

        [ObservableProperty]
        private string _selectedDateQrCode;

        [ObservableProperty]
        private bool _hasSelectedDateQr;

        [ObservableProperty]
        private ObservableCollection<StudentAttendance> _studentsForDate
    = new ObservableCollection<StudentAttendance>();

        private readonly QrState _qrState;
        private readonly FacultyService _facultyService;

        public FacultyViewModel(QrState qrState, FacultyService facultyService)
        {
            _qrState = qrState;
            _facultyService = facultyService;
            SelectedDate = DateTime.Today;
        }

        [RelayCommand]
        public async Task GenerateQr()
        {
            try
            {
                StatusMessage = "Generating QR session...";

                var result = await _facultyService.GenerateTodayQrSessionAsync();

                if (result?.QrSession == null)
                {
                    StatusMessage = "Could not generate QR session.";
                    return;
                }

                
                Passcode = result.QrSession.Code;

                
                _qrState.LastGeneratedValue = Passcode;

                StatusMessage = result.Message; 
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task LoadAttendance()
        {
            try
            {
                StatusMessage = "Loading attendance...";
                StudentsForDate.Clear();

                var result = await _facultyService.GetStudentsAttendanceAsync(SelectedDate);

                if (result?.Students == null || result.Students.Count == 0)
                {
                    StatusMessage = "No attendance data for this date.";
                    return;
                }

                foreach (var s in result.Students)
                    StudentsForDate.Add(s);

                StatusMessage = $"Loaded {StudentsForDate.Count} students for {SelectedDate:yyyy-MM-dd}.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        [RelayCommand]
        public async Task LoadQrForSelectedDateAsync()
        {
            try
            {
                StatusMessage = "Loading QR session for selected date...";
                HasSelectedDateQr = false;
                SelectedDateQrCode = string.Empty;

                var result = await _facultyService.GetQrSessionForDateAsync(SelectedDate);

                if (result?.QrSession == null)
                {
                    StatusMessage = "No QR session found for this date.";
                    return;
                }

                SelectedDateQrCode = result.QrSession.Code;
                HasSelectedDateQr = true;

                StatusMessage = $"QR session loaded for {SelectedDate:yyyy-MM-dd}.";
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
