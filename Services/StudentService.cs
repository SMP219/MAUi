using PApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Media; // for FileResult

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

        public async Task<StudentFaceResponse?> VerifyFaceAsync(FileResult selfie)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            using var content = new MultipartFormDataContent();

            var stream = await selfie.OpenReadAsync();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            content.Add(fileContent, "selfie", selfie.FileName ?? "selfie.jpg");

            return await _apiClient.PostMultipartAsync<StudentFaceResponse>(
                "student/face/verify",
                content,
                token
            );
        }

        public async Task<AttendanceSummaryResponse?> GetAttendanceSummaryAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            return await _apiClient.GetAsync<AttendanceSummaryResponse>(
                "student/attendance/summary",
                bearerToken: token
            );
        }

        public async Task<OutpassResponse?> RequestOutpassAsync(OutpassRequest request)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            return await _apiClient.PostAsync<OutpassRequest, OutpassResponse>(
                "student/outpass/request",
                request,
                bearerToken: token
            );
        }

        public async Task<ComplaintResponse?> SubmitComplaintAsync(ComplaintRequest request)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            return await _apiClient.PostAsync<ComplaintRequest, ComplaintResponse>(
                "student/complaint/submit",
                request,
                bearerToken: token
            );
        }

        public async Task<List<Complaint>?> GetMyComplaintsAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token.");

            return await _apiClient.GetAsync<List<Complaint>>(
                "student/complaints/my",
                bearerToken: token
            );
        }
    }
}
