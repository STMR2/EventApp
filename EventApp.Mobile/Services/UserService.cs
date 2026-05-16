using EventApp.Shared.Models;
using System.Net.Http.Json;

namespace EventApp.Mobile.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private User? _currentUser;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<User?> LoginAsync(LoginDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users/login", dto);
            if (response.IsSuccessStatusCode)
            {
                _currentUser = await response.Content.ReadFromJsonAsync<User>();
                return _currentUser;
            }
            return null;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users/register", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/users/change-password", dto);
            return response.IsSuccessStatusCode;
        }

        public Task<User?> GetCurrentUserAsync()
        {
            return Task.FromResult(_currentUser);
        }
    }
}