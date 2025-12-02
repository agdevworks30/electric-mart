namespace DemoApplication.BAL.Interfaces
{
    using DemoApplication.Model.DTOs;
    using Microsoft.AspNetCore.Identity;

    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<bool> AssignRoleAsync(string userId, string role);
        Task<UserDto?> GetUserByIdAsync(string userId);
        Task<IEnumerable<string>> GetRolesAsync(string userId);
        Task<AuthResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto dto);
    }
}
