using EventApp.Shared.Models;

namespace EventApp.Mobile.Services
{
    public interface IUserService
    {
        Task<User?> LoginAsync(LoginDto dto);
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<bool> ChangePasswordAsync(ChangePasswordDto dto);
        Task<User?> GetCurrentUserAsync();
    }
}