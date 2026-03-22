using PApp.Models;
using PApp.Models.PApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Services
{
    public class AdminService
    {
        private readonly IApiClient _apiClient;

        public AdminService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<AdminCreateResponse?> CreateUserAsync(string Name , string Password , string Role , string Username)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            AdminCreateRequest body;

            if(Role.Equals("student"))
            {
                body = new AdminCreateRequest
                {
                    name = Name,
                    password = Password,
                    role = Role,
                    roll = Username,
                    username = Username

                };
            }else
            {
                body = new AdminCreateRequest 
                {
                    name = Name,
                    password = Password,
                    role = Role,
                    username = Username
                };
            }

            return await _apiClient.PostAsync<AdminCreateRequest, AdminCreateResponse>(
                    "admin/create-user",
                    body,
                    bearerToken: token
                );

        }

        public async Task<AdminCreateResponse?> CreateStudentWithPhotoAsync(string name, string password, string username, string roll, FileResult photo)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            if (photo == null)
                throw new ArgumentNullException(nameof(photo), "Photo is required for students");

            // Build the request object (for consistency, even though we send multipart)
            var studentBody = new AdminCreateRequestStudent
            {
                name = name,
                password = password,
                username = username,
                roll = roll
            };

            using var content = new MultipartFormDataContent();

            // Add form fields
            content.Add(new StringContent(studentBody.name), "name");
            content.Add(new StringContent(studentBody.password), "password");
            content.Add(new StringContent(studentBody.role), "role");
            content.Add(new StringContent(studentBody.username), "username");
            content.Add(new StringContent(studentBody.roll), "roll");

            // Add photo file
            var stream = await photo.OpenReadAsync();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            content.Add(fileContent, "photo", photo.FileName ?? "student_photo.jpg");

            return await _apiClient.PostMultipartAsync<AdminCreateResponse>(
                "admin/create-user",
                content,
                token
            );
        }

        public async Task<AdminDisplayLog?> GetLogsAsync(
    int? limit = null,
    int? userId = null,
    string? action = null,
    bool? success = null)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in as admin.");

            var queryParts = new List<string>();

            // Enforce: 1 <= limit <= 1000 (API max)
            int effectiveLimit = limit ?? 100;
            if (effectiveLimit <= 0) effectiveLimit = 1;
            if (effectiveLimit > 1000) effectiveLimit = 1000;

            queryParts.Add($"limit={effectiveLimit}");

            if (userId.HasValue)
                queryParts.Add($"user_id={userId.Value}");

            if (!string.IsNullOrWhiteSpace(action))
                queryParts.Add($"action={Uri.EscapeDataString(action)}");

            if (success.HasValue)
                queryParts.Add($"success={(success.Value ? "1" : "0")}");

            var queryString = queryParts.Count > 0
                ? "?" + string.Join("&", queryParts)
                : string.Empty;

            var path = "admin/logs" + queryString;

            return await _apiClient.GetAsync<AdminDisplayLog>(path, bearerToken: token);
        }


        public async Task<LocationResponse?> SetLocationAsync(double latitude, double longitude)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in as admin.");

            var body = new LocationR
            {
                Latitude = latitude,
                Longitude = longitude
            };

            // POST /admin/location
            return await _apiClient.PostAsync<LocationR, LocationResponse>(
                "admin/location",
                body,
                bearerToken: token
            );
        }

        public async Task<List<PendingOutpass>?> GetPendingOutpassesAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            return await _apiClient.GetAsync<List<PendingOutpass>>(
                "admin/outpasses/pending",
                bearerToken: token
            );
        }

        public async Task<string?> ApproveOrRejectOutpassAsync(int outpassId, string action, string? reply = null)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            var body = new
            {
                action = action,
                reply = reply
            };

            var response = await _apiClient.PostAsync<object, Dictionary<string, string>>(
                $"admin/outpass/{outpassId}/action",
                body,
                bearerToken: token
            );

            return response?["message"];
        }

        public async Task<SecurityVerifyResponse?> VerifyOutpassAsync(FileResult selfie)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token. Please log in again.");

            if (selfie == null)
                throw new ArgumentNullException(nameof(selfie), "Selfie photo required");

            using var content = new MultipartFormDataContent();

            var stream = await selfie.OpenReadAsync();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            content.Add(fileContent, "selfie", selfie.FileName ?? "selfie.jpg");

            return await _apiClient.PostMultipartAsync<SecurityVerifyResponse>(
                "admin/security/outpass/verify",
                content,
                bearerToken: token
            );
        }

        public async Task<List<Complaint>?> GetPendingComplaintsAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token.");

            return await _apiClient.GetAsync<List<Complaint>>(
                "admin/complaints/pending",
                bearerToken: token
            );
        }

        public async Task<string?> ReplyToComplaintAsync(int complaintId, string reply)
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("No auth token.");

            var body = new
            {
                reply = reply
            };

            var response = await _apiClient.PostAsync<object, Dictionary<string, string>>(
                $"admin/complaint/{complaintId}/reply",
                body,
                bearerToken: token
            );

            return response?["message"];
        }

    }
}
