using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Users;
using Ratel_Api.Interfaces;
using Ratel_Api.Entities;
using AutoMapper;

namespace Ratel_Api.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UserService> _logger;
        private readonly IMapper _mapper;
        public UserService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<UserService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task<ApiResponse<ReturnUserDto>> AddAsync(AddUserDto dto, CancellationToken ct = default)
        {
            try
            {
                if (dto.Password != dto.ConfirmPassword)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Passwords do not match.");

                var existingUser = await _userManager.FindByEmailAsync(dto.Email);
                if (existingUser != null)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "User already exists with this email.");

                var user = new AppUser
                {
                    //FullName = dto.FullName,
                    //NationalId = dto.NationalId,
                    //BirthDate = (DateTime)dto.BirthDate,
                    //Education = dto.Education,
                    //PhoneNumber = dto.PhoneNumber,
                    //Experience = dto.Experience,
                    //Address = dto.Address,
                    //Courses = dto.Courses,
                    //UserName = dto.Email,
                    //Email = dto.Email,
                    //MaritalStatus = dto.MaritalStatus,
                    //MemorizationLevel = dto.MemorizationLevel,
                    //PassportNumber = dto.PassportNumber,
                    //JobTitle = dto.JobTitle,
                    //IsIjazah = dto.IsIjazah
                };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, string.Join("; ", result.Errors.Select(e => e.Description)));

                if (!string.IsNullOrWhiteSpace(dto.SelectedRole))
                {
                    if (!await _roleManager.RoleExistsAsync(dto.SelectedRole))
                        await _roleManager.CreateAsync(new IdentityRole(dto.SelectedRole));

                    await _userManager.AddToRoleAsync(user, dto.SelectedRole);
                }

                var returnDto = new ReturnUserDto
                {
                    //Id = user.Id,
                    //FullName = user.FullName,
                    //PhoneNumber = user.PhoneNumber,
                    //Address = user.Address,
                    //IsIjazah = (bool)user.IsIjazah,
                    //SelectedRole = dto.SelectedRole
                };

                return ApiResponse<ReturnUserDto>.Success(returnDto, "User created successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user.");
                return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.InternalServerError, "An error occurred while creating the user.");
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(string id, UpdateUserDto dto, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "User not found.");

                //user.FullName = dto.FullName;
                //user.NationalId = dto.NationalId;
                //user.BirthDate = (DateTime)dto.BirthDate;
                //user.Education = dto.Education;
                //user.PhoneNumber = dto.PhoneNumber;
                //user.Experience = dto.Experience;
                //user.Address = dto.Address;
                //user.Courses = dto.Courses;
                //user.Email = dto.Email;
                //user.UserName = dto.Email;
                //user.MaritalStatus = dto.MaritalStatus;
                //user.MemorizationLevel = dto.MemorizationLevel;
                //user.PassportNumber = dto.PassportNumber;
                //user.JobTitle = dto.JobTitle;
                //user.IsIjazah = dto.IsIjazah;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, string.Join("; ", updateResult.Errors.Select(e => e.Description)));

                if (!string.IsNullOrWhiteSpace(dto.SelectedRole))
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    await _userManager.RemoveFromRolesAsync(user, roles);
                    if (!await _roleManager.RoleExistsAsync(dto.SelectedRole))
                        await _roleManager.CreateAsync(new IdentityRole(dto.SelectedRole));

                    await _userManager.AddToRoleAsync(user, dto.SelectedRole);
                }

                if (!string.IsNullOrEmpty(dto.NewPassword))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                    if (!passwordResult.Succeeded)
                        return ApiResponse<string>.Error(HttpStatusCode.BadRequest, string.Join("; ", passwordResult.Errors.Select(e => e.Description)));
                }

                return ApiResponse<string>.Success("User updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user {UserId}.", id);
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "An error occurred while updating the user.");
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(string id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "User not found.");

                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, string.Join("; ", result.Errors.Select(e => e.Description)));

                return ApiResponse<string>.Success("User deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user {UserId}.", id);
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "An error occurred while deleting the user.");
            }
        }

        public async Task<ApiResponse<IEnumerable<GetUserDto>>> GetAllAsync(CancellationToken ct = default)
        {
            try
            {
                var users = await _userManager.Users.ToListAsync(ct);
                if (!users.Any())
                    return ApiResponse<IEnumerable<GetUserDto>>.Error(HttpStatusCode.NotFound, "No users found.");

                var dtos = new List<GetUserDto>();
                foreach (var user in users)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    //dtos.Add(new GetUserDto
                    //{
                    //    Id = user.Id,
                    //    FullName = user.FullName,
                    //    PhoneNumber = user.PhoneNumber,
                    //    Address = user.Address,
                    //    IsIjazah = (bool)user.IsIjazah,
                    //    SelectedRole = roles.FirstOrDefault() ?? string.Empty
                    //});
                }

                return ApiResponse<IEnumerable<GetUserDto>>.Success(dtos, "Users retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving users.");
                return ApiResponse<IEnumerable<GetUserDto>>.Error(HttpStatusCode.InternalServerError, "An error occurred while retrieving users.");
            }
        }

        //public async Task<ApiResponse<GetUserDto>> GetByIdAsync(string id, CancellationToken ct = default)
        //{
        //    try
        //    {
        //        var user = await _userManager.FindByIdAsync(id);
        //        if (user == null)
        //            return ApiResponse<GetUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

        //        var roles = await _userManager.GetRolesAsync(user);

        //        var dto = new GetUserDto
        //        //{
        //        //    Id = user.Id,
        //        //    FullName = user.FullName,
        //        //    PhoneNumber = user.PhoneNumber,
        //        //    Address = user.Address,
        //        //    IsIjazah = (bool)user.IsIjazah,
        //        //    SelectedRole = roles.FirstOrDefault() ?? string.Empty
        //        //};

        //        return ApiResponse<GetUserDto>.Success(dto, "User retrieved successfully.");
        ////    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error occurred while retrieving user {UserId}.", id);
        //        return ApiResponse<GetUserDto>.Error(HttpStatusCode.InternalServerError, "An error occurred while retrieving the user.");
        //    }
        //}
        public async Task<ApiResponse<GetUserDto>> DetailsAsync(string id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching user details {Id}", id);

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return ApiResponse<GetUserDto>.Error(HttpStatusCode.NotFound, "User not found");

            var roles = await _userManager.GetRolesAsync(user);
            var dto = _mapper.Map<GetUserDto>(user);

            return ApiResponse<GetUserDto>.Success(dto);
        }
    }
}

