using LibraryManagementSystem.DTOs.Auth;

namespace LibraryManagementSystem.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);

        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);

        Task<bool> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);

        Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    }
}