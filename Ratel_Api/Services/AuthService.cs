using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Auth;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Ratel_Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly JWT _jwt;
        private readonly ILogger<AuthService> _logger;
        public AuthService(UserManager<AppUser> userManager, IOptions<JWT> jwt, SignInManager<AppUser> signInManager, IEmailSender emailSender, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _jwt = jwt.Value;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = logger;
        }
        public async Task<ApiResponse<UserResponse>> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
                return ApiResponse<UserResponse>.Error(HttpStatusCode.NotFound, "User not found.");

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded)
                return ApiResponse<UserResponse>.Error(HttpStatusCode.BadRequest, "Invalid password.");

            if (!user.EmailConfirmed)
            {
                return ApiResponse<UserResponse>.Error(HttpStatusCode.Forbidden, "Email not confirmed. Please enter the OTP sent to your email.");
            }

            var jwtSecurityToken = await CreateJwtToken(user);

            UserResponse userResponse = new UserResponse
            {
                Id = user.Id,
                Email = loginDto.Email,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
            };

            return ApiResponse<UserResponse>.Success(userResponse, "User login successful.");
        }

        public async Task<ApiResponse<UserResponse>> ConfirmEmailOtp(ConfirmEmailOtpDto emailOtpDto)
        {
            var user = await _userManager.FindByEmailAsync(emailOtpDto.Email);
            if (user == null)
                return ApiResponse<UserResponse>.Error(HttpStatusCode.NotFound, "User not found.");

            if (user.EmailConfirmed)
                return ApiResponse<UserResponse>.Error(HttpStatusCode.BadRequest, "Email is already confirmed.");

            if (user.EmailConfirmationCode == emailOtpDto.Code && user.EmailConfirmationCodeExpiresAt > DateTime.UtcNow)
            {
                user.EmailConfirmed = true;
                user.EmailConfirmationCode = null;
                user.EmailConfirmationCodeExpiresAt=null;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return ApiResponse<UserResponse>.Error(HttpStatusCode.InternalServerError);

                return ApiResponse<UserResponse>.Success(null, "Email confirmed successfully.");
            }

            return ApiResponse<UserResponse>.Error(HttpStatusCode.BadRequest, "Invalid or expired confirmation code.");
        }
        private async Task<JwtSecurityToken> CreateJwtToken(AppUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.signingKey));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
        public async Task<ApiResponse<string>> VerifyResetCodeAsync(VerifyResetCodeDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "User not found.");
            }

            var storedCode = await _userManager.GetAuthenticationTokenAsync(user, "Default", "ResetPasswordCode");

            if (storedCode == null || storedCode != model.Code)
            {
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Invalid or expired reset code.");
            }

            return ApiResponse<string>.Success("Verification code is valid.");
        }
        public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "User not found.");
            }

            var storedCode = await _userManager.GetAuthenticationTokenAsync(user, "Default", "ResetPasswordCode");

            if (storedCode == null)
            {
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Reset code is expired or not verified.");
            }

            if (model.NewPassword != model.ConfirmPassword)
            {
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Passwords do not match.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, $"Failed to reset password: {errors}");
            }

            await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "ResetPasswordCode");

            return ApiResponse<string>.Success("Password has been reset successfully.");
        }
        public async Task<ApiResponse<string>> RegisterAsync(RegisterDto model)
        {
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Email is already in use.");
            }


            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
    

            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, $"User creation failed: {errors}");
            }

            await _userManager.AddToRoleAsync(user, "User");

            return ApiResponse<string>.Success("User registered successfully.");

        }
        public async Task<ApiResponse<string>> SendResetCodeAsync(ForgotPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "User not found.");
            }

            var code = new Random().Next(100000, 999999).ToString();

            await _userManager.RemoveAuthenticationTokenAsync(user, "Default", "ResetPasswordCode");
            await _userManager.SetAuthenticationTokenAsync(user, "Default", "ResetPasswordCode", code);

            await _emailSender.SendEmailAsync(
                model.Email,
                "Password Reset Code",
                $"Your password reset code is: <b>{code}</b>. It expires in 10 minutes.");

            return ApiResponse<string>.Success("A verification code has been sent to your email.");
        }

    }
}
