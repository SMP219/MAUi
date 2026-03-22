using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PApp.Models;
using PApp.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PApp.ViewModels
{
    public partial class AttendanceSummaryViewModel : ObservableObject
    {
        private readonly StudentService _studentService;

        [ObservableProperty]
        private double overallPercentage;

        [ObservableProperty]
        private int totalClasses;

        [ObservableProperty]
        private int presentClasses;

        [ObservableProperty]
        private string summaryMessage = "Loading attendance summary...";

        public ObservableCollection<FacultyAttendance> FacultyBreakdown { get; } = new();

        public AttendanceSummaryViewModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        [RelayCommand]
        private async Task LoadAttendanceSummary()
        {
            try
            {
                SummaryMessage = "Loading...";

                var result = await _studentService.GetAttendanceSummaryAsync();

                if (result == null)
                {
                    SummaryMessage = "Failed to load attendance summary.";
                    return;
                }

                OverallPercentage = result.overall_percentage;
                TotalClasses = result.total_classes;
                PresentClasses = result.present_classes;

                FacultyBreakdown.Clear();
                foreach (var faculty in result.faculty_breakdown)
                {
                    FacultyBreakdown.Add(faculty);
                }

                SummaryMessage = $"Overall: {OverallPercentage:F2}% ({PresentClasses}/{TotalClasses} classes)";
            }
            catch (Exception ex)
            {
                SummaryMessage = $"Error: {ex.Message}";
            }
        }
    }
}