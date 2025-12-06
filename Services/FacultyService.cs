using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PApp.Models;

namespace PApp.Services
{
    public class FacultyService
    {
        private readonly IApiClient _apiClient;

        public FacultyService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<QRSessionResponse?> GenerateTodayQrSessionAsync()
        {
            // Get token saved during login
            var token = await SecureStorage.GetAsync("auth_token");

            if (string.IsNullOrEmpty(token))
            {
                throw new InvalidOperationException("No auth token found. User not logged in.");
            }

            // Calls: POST {BaseAddress}/faculty/qr-sessions
            return await _apiClient.PostAsync<QRSessionResponse>(
                "faculty/qr-sessions",
                bearerToken: token
            );
        }

        public async Task<FacultyAttendanceTodayResponse?> GetStudentsAttendanceAsync(DateTime? date = null)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token found. Please log in as faculty.");

            var path = "faculty/students/attendance/today";

            if (date.HasValue)
            {
                // API expects YYYY-MM-DD
                var dateStr = date.Value.ToString("yyyy-MM-dd");
                path += $"?date={dateStr}";
            }

            return await _apiClient.GetAsync<FacultyAttendanceTodayResponse>(
                path,
                bearerToken: token
            );
        }


        public async Task<QRSessionResponse?> GetQrSessionForDateAsync(DateTime? date)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in.");

            var path = "faculty/qr-sessions/today";

            if (date.HasValue)
            {
                var dateStr = date.Value.ToString("yyyy-MM-dd");
                path += $"?date={dateStr}";
            }

            return await _apiClient.GetAsync<QRSessionResponse>(path, bearerToken: token);
        }
    }

}
