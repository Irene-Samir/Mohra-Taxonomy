using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<string> RegisterAsync(RegisterDto dto);
        Task<int> GetUsersCountAsync();
        Task<List<UserDto>> GetUsersAsync();
    }
}