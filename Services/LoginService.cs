using PApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Services
{
    public class LoginService
    {
        private readonly IApiClient _apiClient;

        public LoginService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<LoginResponse?> LoginAsync(string username, string password)
        {
            var body = new LoginRequest
            {
                Username = username,
                Password = password
            };

            // This becomes: POST {BaseAddress}/login
            return _apiClient.PostAsync<LoginRequest, LoginResponse>("login", body);
        }
    }

}
