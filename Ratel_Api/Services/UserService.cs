using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Users;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UserService> _logger;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _dbContext = new ApplicationDbContext();

        public UserService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<UserService> logger,
            IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ApiResponse<ReturnUserDto>> AddAsync(AddUserDto dto, CancellationToken ct = default)
        {
            try
            {
                if (dto.Password != dto.ConfirmPassword)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Passwords do not match.");


                if (await _userManager.FindByEmailAsync(dto.Email) != null)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Email already in use.");

                if (_userManager.Users.Any(u => u.PhoneNumber == dto.PhoneNumber))
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Phone number already in use.");
                if (await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .AnyAsync(u => u.Person.Employee.NationalId == dto.NationalId, ct))
                {
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "National ID already in use.");
                }
                
               var user = _mapper.Map<AppUser>(dto);
                var person = _mapper.Map<Person>(dto);
                var employee = _mapper.Map<Employee>(dto);

                user.Person = person;
                person.Employee = employee;

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, string.Join("; ", result.Errors.Select(e => e.Description)));

                if (!string.IsNullOrWhiteSpace(dto.SelectedRole))
                {
                    if (!await _roleManager.RoleExistsAsync(dto.SelectedRole))
                        return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Invalid role.");

                    await _userManager.AddToRoleAsync(user, dto.SelectedRole);
                }

                var returnDto = _mapper.Map<ReturnUserDto>(user);
                var roles = await _userManager.GetRolesAsync(user);
                returnDto.Role = roles.FirstOrDefault();

                return ApiResponse<ReturnUserDto>.Success(returnDto, "User created successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user.");
                return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.InternalServerError, "Error creating user.");
            }
        }

        public async Task<ApiResponse<ReturnUserDto>> UpdateAsync(string id, UpdateUserDto dto, CancellationToken ct = default)
        {
            try
            {
                // STEP 1: Load the user and all related entities
                var user = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

                // STEP 2: Manually map properties
                // Update AppUser properties (handled by AutoMapper)
                _mapper.Map(dto, user);
                user.UserName = dto.Email;

                // Manually map Person properties from the DTO
                if (user.Person != null)
                {
                    _mapper.Map(dto, user.Person);

                    // Manually map Employee properties from the DTO
                    if (user.Person.Employee != null)
                    {
                        _mapper.Map(dto, user.Person.Employee);
                    }
                }

                // STEP 3: Use UserManager to update
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, string.Join("; ", updateResult.Errors.Select(e => e.Description)));

                // The rest of your role and password update logic is correct.
                if (!string.IsNullOrWhiteSpace(dto.SelectedRole))
                {
                    if (!await _roleManager.RoleExistsAsync(dto.SelectedRole))
                        return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Invalid role.");

                    var roles = await _userManager.GetRolesAsync(user);
                    await _userManager.RemoveFromRolesAsync(user, roles);
                    await _userManager.AddToRoleAsync(user, dto.SelectedRole);
                }

                if (!string.IsNullOrEmpty(dto.NewPassword))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                    if (!passwordResult.Succeeded)
                        return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, string.Join("; ", passwordResult.Errors.Select(e => e.Description)));
                }

                var returnDto = _mapper.Map<ReturnUserDto>(user);
                var updatedRoles = await _userManager.GetRolesAsync(user);
                returnDto.Role = updatedRoles.FirstOrDefault();

                return ApiResponse<ReturnUserDto>.Success(returnDto, "User updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.InternalServerError, "Error updating user.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(string id, CancellationToken ct = default)
        {
            try
            {
                // Load the user and the related Person/Employee entities
                var user = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<bool>.Error(HttpStatusCode.NotFound, "User not found.");

            
                if (user.Person?.Employee != null)
                {
                    _dbContext.Employees.Remove(user.Person.Employee);
                }

                if (user.Person != null)
                {
                    _dbContext.People.Remove(user.Person);
                }

                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                    return ApiResponse<bool>.Error(HttpStatusCode.BadRequest, string.Join("; ", result.Errors.Select(e => e.Description)));

                return ApiResponse<bool>.Success(true, "User deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                return ApiResponse<bool>.Error(HttpStatusCode.InternalServerError, "Error deleting user.");
            }
        }

        public async Task<ApiResponse<IEnumerable<GetUserDto>>> GetAllAsync(CancellationToken ct = default)
        {
            try
            {
                var users = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .ToListAsync(ct);

                if (!users.Any())
                    return ApiResponse<IEnumerable<GetUserDto>>.Error(HttpStatusCode.NotFound, "No users found.");

                var dtos = new List<GetUserDto>();
                foreach (var user in users)
                {
                    var dto = new GetUserDto
                    {
                        Id = user.Id,
                        FullName = user.Person?.FullName,
                        PhoneNumber = user.PhoneNumber, 
                        Address = user.Person?.Address,
                        IsIjazah = user.Person?.Employee?.IsIjazah ?? false,
                    };

                    var roles = await _userManager.GetRolesAsync(user);
                    dto.SelectedRole = roles.FirstOrDefault() ?? string.Empty;
                    dtos.Add(dto);
                }

                return ApiResponse<IEnumerable<GetUserDto>>.Success(dtos, "Users retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users.");
                return ApiResponse<IEnumerable<GetUserDto>>.Error(HttpStatusCode.InternalServerError, "Error retrieving users.");
            }
        }
        public async Task<ApiResponse<GetUserDto>> GetByIdAsync(string id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<GetUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

                var dto = new GetUserDto
                {
                    Id = user.Id,
                    FullName = user.Person?.FullName,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Person?.Address,
                    IsIjazah = user.Person?.Employee?.IsIjazah ?? false
                };

                var roles = await _userManager.GetRolesAsync(user);
                dto.SelectedRole = roles.FirstOrDefault() ?? string.Empty;

                return ApiResponse<GetUserDto>.Success(dto, "User retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {UserId}", id);
                return ApiResponse<GetUserDto>.Error(HttpStatusCode.InternalServerError, "Error retrieving user.");
            }
        }
        public async Task<ApiResponse<UserDetailsDto>> DetailsAsync(string id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<UserDetailsDto>.Error(HttpStatusCode.NotFound, "User not found.");

                var dto = new UserDetailsDto
                {
                    Id = user.Id,
                    FullName = user.Person?.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,

                    Address = user.Person?.Address,
                    IsIjazah = user.Person?.Employee?.IsIjazah ?? false,
                    NationalId = user.Person?.Employee?.NationalId,
                    MaritalStatus = user.Person?.Employee?.MaritalStatus,
                    Education = user.Person?.Employee?.Education,
                    JobTitle = user.Person?.Employee?.JobTitle,
                    MemorizationLevel = user.Person?.Employee?.MemorizationLevel,
                    PassportNumber = user.Person?.Employee?.PassportNumber,
                };

                var roles = await _userManager.GetRolesAsync(user);
                dto.Role = roles.FirstOrDefault() ?? string.Empty;

                return ApiResponse<UserDetailsDto>.Success(dto, "User details retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user details {UserId}", id);
                return ApiResponse<UserDetailsDto>.Error(HttpStatusCode.InternalServerError, "Error retrieving user details.");
            }
        }
    
    }
}

