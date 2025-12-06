using PApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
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

    }
}
