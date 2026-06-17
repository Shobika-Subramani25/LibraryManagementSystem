using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Auth;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryManagementSystem.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public AuthService(
            AppDbContext context,
            IConfiguration configuration,
            IMapper mapper,
            IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email);

            if (existingUser != null)
            {
                throw new AppException("Email already exists.", 400);
            }

            var userRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == "User");

            if (userRole == null)
            {
                throw new AppException("User role not found.", 400);
            }

            var user = _mapper.Map<User>(registerDto);
            user.RoleId = userRole.RoleId;
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _emailService.SendEmailAsync(
    user.Email,
    "Welcome to Library Management System",
    $"Hello {user.Name}, your account has been created successfully.");

            return GenerateAuthResponse(
                user,
                userRole.RoleName,
                "User registered successfully!");
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null)
            {
                throw new AppException("Invalid email or password.", 400);
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(
                loginDto.Password,
                user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new AppException("Invalid email or password.", 400);
            }

            var notification = new Notification
            {
                UserId = user.UserId,
                NotificationType = "Login",
                Message = "Account login successful.",
                NotificationDate = DateTime.Now,
                Status = "Unread"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            await _emailService.SendEmailAsync(
                user.Email,
                "Library Login Notification",
                $"Hello {user.Name}, your account was successfully logged in on {DateTime.Now}.");

            return GenerateAuthResponse(
                user,
                user.Role?.RoleName ?? string.Empty,
                "Login successful!");
        }

        private AuthResponseDto GenerateAuthResponse(
            User user,
            string roleName,
            string message)
        {
            var expiryMinutes = Convert.ToInt32(_configuration["Jwt:ExpiryMinutes"]);
            var expiry = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var token = GenerateJwtToken(user, roleName, expiry);

            return new AuthResponseDto
            {
                Message = message,
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                Role = roleName,
                Token = token,
                Expiry = expiry
            };
        }

        private string GenerateJwtToken(User user, string roleName, DateTime expiry)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, roleName)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == forgotPasswordDto.Email);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            var existingToken = await _context.PasswordResetRequests
    .FirstOrDefaultAsync(r =>
        r.UserId == user.UserId &&
        r.IsUsed == false &&
        r.ExpiryTime > DateTime.Now);

            if (existingToken != null)
            {
                throw new AppException(
                    "A valid reset token has already been sent to your email.",
                    400);
            }

            var token = Guid.NewGuid().ToString();

            var resetRequest = new PasswordResetRequest
            {
                UserId = user.UserId,
                ResetToken = token,
                ExpiryTime = DateTime.Now.AddMinutes(30),
                IsUsed = false
            };

            _context.PasswordResetRequests.Add(resetRequest);
            await _context.SaveChangesAsync();

            await _emailService.SendEmailAsync(
                user.Email,
                "Library Password Reset",
                $"Use this token to reset your password: {token}");

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var resetRequest = await _context.PasswordResetRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r =>
                    r.ResetToken == resetPasswordDto.Token &&
                    r.IsUsed == false);

            if (resetRequest == null)
            {
                throw new AppException("Invalid reset token.", 400);
            }

            if (resetRequest.ExpiryTime < DateTime.Now)
            {
                throw new AppException("Reset token has expired.", 400);
            }

            if (resetRequest.User == null)
            {
                throw new AppException("User not found.", 404);
            }

            resetRequest.User.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(resetPasswordDto.NewPassword);

            resetRequest.IsUsed = true;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}