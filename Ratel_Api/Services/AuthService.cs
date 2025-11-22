using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Auth;
using Ratel_Api.Dto.Users;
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
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly JWT _jwt;
        private readonly ILogger<AuthService> _logger;
        public AuthService(UserManager<AppUser> userManager, IOptions<JWT> jwt, SignInManager<AppUser> signInManager, IEmailSender emailSender, ILogger<AuthService> logger,ApplicationDbContext context)
        {
            _context = context;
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
                return ApiResponse<UserResponse>.Error(HttpStatusCode.BadRequest, "بيانات تسجيل الدخول غير صحيحة.");

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded)
                return ApiResponse<UserResponse>.Error(HttpStatusCode.BadRequest, "بيانات تسجيل الدخول غير صحيحة.");

            var roles = await _userManager.GetRolesAsync(user);

           if (!string.IsNullOrEmpty(loginDto.RoleType) && !roles.Contains(loginDto.RoleType))
                return ApiResponse<UserResponse>.Error(HttpStatusCode.Forbidden, "هذا المستخدم لا يملك الصلاحية المطلوبة.");

                
            var jwtSecurityToken = await CreateJwtToken(user);

            UserResponse userResponse = new UserResponse
            {
                Id = user.Id,
                Email = loginDto.Email,
                SelectedRole = loginDto.RoleType, 
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
            };
            if (roles.Contains("معلم"))
            {
                var teacher = await _context.Teachers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.UserId == user.Id);

                if (teacher != null)
                    userResponse.Id = teacher.Id;
            }

            return ApiResponse<UserResponse>.Success(userResponse, "تم تسجيل الدخول بنجاح.");
 
        }



        private async Task<JwtSecurityToken> CreateJwtToken(AppUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim(ClaimTypes.Role, role));

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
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
        public async Task<ApiResponse<CurrentUserDto>> GetCurrentUserAsync(ClaimsPrincipal user, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب بيانات المستخدم الحالي من التوكن");

            if (user?.Identity == null || !user.Identity.IsAuthenticated)
            {
                return ApiResponse<CurrentUserDto>.Error(
                    HttpStatusCode.Unauthorized,
                    "User is not authenticated.");
            }

            var userId = _userManager.GetUserId(user);
            if (string.IsNullOrEmpty(userId))
            {
                return ApiResponse<CurrentUserDto>.Error(
                    HttpStatusCode.Unauthorized,
                    "User id not found in token.");
            }

            var appUser = await _userManager.FindByIdAsync(userId);
            if (appUser == null)
            {
                return ApiResponse<CurrentUserDto>.Error(
                    HttpStatusCode.NotFound,
                    "User not found.");
            }

            var roles = await _userManager.GetRolesAsync(appUser);
            var selectedRole = roles.FirstOrDefault() ?? string.Empty;

            var dto = new CurrentUserDto
            {
                Id = appUser.Id,
                UserName = appUser is { } && !string.IsNullOrWhiteSpace(appUser.UserName)
                    ? appUser.UserName
                    : appUser.Email ?? string.Empty,
                Email = appUser.Email ?? string.Empty,
                Role = selectedRole
            };

            return ApiResponse<CurrentUserDto>.Success(dto);
        }


    }
}
