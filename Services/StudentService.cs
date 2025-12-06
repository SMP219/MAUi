using PApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Services
{
    public class StudentService
    {
        private readonly IApiClient _apiClient;

        public StudentService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<MarkAttendanceResponse?> MarkAttendanceAsync(string code)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            var body = new MarkAttendanceRequest
            {
                Code = code
            };

            // POST /student/attendance/mark
            return await _apiClient.PostAsync<MarkAttendanceRequest, MarkAttendanceResponse>(
                "student/attendance/mark",
                body,
                bearerToken: token
            );
        }

        public async Task<LocationR?> GetAllowedLocationAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in as student.");

            // GET /student/location
            return await _apiClient.GetAsync<LocationR>(
                "student/location",
                bearerToken: token
            );
        }
    }
}
