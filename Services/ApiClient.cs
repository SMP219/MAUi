using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PApp.Services
{
    public interface IApiClient
    {
        Task<T?> GetAsync<T>(string path);

        Task<T?> GetAsync<T>(string path, string? bearerToken);

        Task<TResponse?> PostAsync<TRequest, TResponse>(string path, TRequest body);

        Task<TResponse?> PostAsync<TResponse>(string path, string? bearerToken = null);

        Task<TResponse?> PostAsync<TRequest, TResponse>(string path, TRequest body, string? bearerToken);

        Task<TResponse?> PostMultipartAsync<TResponse>(string path, MultipartFormDataContent content, string? bearerToken = null);
    }

    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<T?> GetAsync<T>(string path)
        {

            return _httpClient.GetFromJsonAsync<T>(path);
        }

        public async Task<T?> GetAsync<T>(string path, string? bearerToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);

            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return default;

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(string path, TRequest body)
        {

            var response = await _httpClient.PostAsJsonAsync(path, body);

            if (!response.IsSuccessStatusCode)
            {

                return default;
            }


            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<TResponse?> PostAsync<TResponse>(string path, string? bearerToken = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path);

            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return default;

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(string path, TRequest body, string? bearerToken)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = JsonContent.Create(body)
            };

            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return default;

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }

        public async Task<TResponse?> PostMultipartAsync<TResponse>(string path, MultipartFormDataContent content, string? bearerToken = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = content
            };

            if (!string.IsNullOrEmpty(bearerToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            return await response.Content.ReadFromJsonAsync<TResponse>();
        }
    }
}
