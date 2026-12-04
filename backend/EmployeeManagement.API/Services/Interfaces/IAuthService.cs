using EmployeeManagement.API.DTOs.Auth;

namespace EmployeeManagement.API.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);

    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);

    Task<AuthResponseDto> ChangePasswordAsync(
    string userId,
    ChangePasswordDto dto);
}