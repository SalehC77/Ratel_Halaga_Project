using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Users;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UserService> _logger;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _dbContext;

        public UserService(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<UserService> logger,
            IMapper mapper,ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
            _mapper = mapper;
            _dbContext = dbContext;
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

                var person = new Person
                {
                    FullName = dto.FullName,
                    PhoneNumber = dto.PhoneNumber,
                    Address = dto.Address,
                    BirthDate = dto.BirthDate
                };

                var employee = new Employee
                {
                    JobTitle = dto.JobTitle,
                    Education = dto.Education,
                    Experience = dto.Experience,
                    Courses = dto.Courses,
                    NationalId = dto.NationalId,
                    MaritalStatus = dto.MaritalStatus,
                    MemorizationLevel = dto.MemorizationLevel,
                    PassportNumber = dto.PassportNumber,
                    IsMojaz = dto.IsMojaz,
                    Person = person
                };

                var user = new AppUser
                {
                    Email = dto.Email,
                    UserName = dto.Email,
                    Person = person
                };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest,
                        string.Join("; ", result.Errors.Select(e => e.Description)));

                if (dto.Roles?.Any() == true)
                {
                    foreach (var role in dto.Roles)
                    {
                        if (!await _roleManager.RoleExistsAsync(role))
                            return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, $"Invalid role: {role}");
                    }

                    await _userManager.AddToRolesAsync(user, dto.Roles);

                    if (dto.Roles.Contains("معلم") || dto.Roles.Contains("معلمة"))
                    {
                        var teacher = new Teacher
                        {
                            AmountOfMemorization = dto.MemorizationLevel ?? "غير محدد",
                            UserId = user.Id,
                            Employee = employee,
                            Person = person,
                        };

                        _dbContext.Teachers.Add(teacher);
                        await _dbContext.SaveChangesAsync(ct);
                    }
                }

                var roles = await _userManager.GetRolesAsync(user);

                var returnDto = new ReturnUserDto
                {
                    Id = user.Id,
                    FullName = person.FullName,
                    Email = user.Email,
                    PhoneNumber = person.PhoneNumber,
                    Roles = roles.ToList()
                };

                if (roles.Contains("معلم") || roles.Contains("معلمة"))
                {
                    var teacher = await _dbContext.Teachers
                        .FirstOrDefaultAsync(t => t.UserId == user.Id, ct);

                    if (teacher != null)
                    {
                        returnDto.TeacherId = teacher.TeacherId;
                        returnDto.AmountOfMemorization = teacher.AmountOfMemorization;
                    }
                }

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
                var user = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

                _mapper.Map(dto, user);
                user.UserName = dto.Email;

                if (user.Person != null)
                {
                    _mapper.Map(dto, user.Person);

                    if (user.Person.Employee != null)
                    {
                        _mapper.Map(dto, user.Person.Employee);
                    }
                }

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest,
                        string.Join("; ", updateResult.Errors.Select(e => e.Description)));

                if (dto.Roles?.Any() == true)
                {
                    foreach (var role in dto.Roles)
                    {
                        if (!await _roleManager.RoleExistsAsync(role))
                            return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, $"Invalid role: {role}");
                    }

                    var existingRoles = await _userManager.GetRolesAsync(user);
                    await _userManager.RemoveFromRolesAsync(user, existingRoles);
                    await _userManager.AddToRolesAsync(user, dto.Roles);
                }

                if (!string.IsNullOrEmpty(dto.NewPassword))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
                    if (!passwordResult.Succeeded)
                        return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest,
                            string.Join("; ", passwordResult.Errors.Select(e => e.Description)));
                }

                var updatedRoles = await _userManager.GetRolesAsync(user);
                var teacher = await _dbContext.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id, ct);

                if (updatedRoles.Contains("معلم") || updatedRoles.Contains("معلمة"))
                {
                    if (teacher == null)
                    {
                        teacher = new Teacher
                        {
                            AmountOfMemorization = dto.MemorizationLevel ?? user.Person?.Employee?.MemorizationLevel ?? "غير محدد",
                            UserId = user.Id,
                            PersonId = user.Person?.PersonId,
                            EmployeeId = user.Person?.Employee?.EmployeeId
                        };
                        _dbContext.Teachers.Add(teacher);
                    }
                    else
                    {
                        teacher.AmountOfMemorization = dto.MemorizationLevel ?? teacher.AmountOfMemorization;
                        teacher.PersonId = user.Person?.PersonId;
                        teacher.EmployeeId = user.Person?.Employee?.EmployeeId;
                    }

                    await _dbContext.SaveChangesAsync(ct);
                }
                else
                {
                    if (teacher != null)
                    {
                       _dbContext.Teachers.Remove(teacher);
                        await _dbContext.SaveChangesAsync(ct);
                    }
                }

                var returnDto = new ReturnUserDto
                {
                    Id = user.Id,
                    FullName = user.Person?.FullName ?? string.Empty,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Roles = updatedRoles.ToList()
                };

                if (teacher != null)
                {
                    returnDto.TeacherId = teacher.TeacherId;
                    returnDto.AmountOfMemorization = teacher.AmountOfMemorization;
                }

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
                var user = await _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<bool>.Error(HttpStatusCode.NotFound, "User not found.");

                var teacher = await _dbContext.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id, ct);
                if (teacher != null)
                {
                    _dbContext.Teachers.Remove(teacher);
                }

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
                    return ApiResponse<bool>.Error(HttpStatusCode.BadRequest,
                        string.Join("; ", result.Errors.Select(e => e.Description)));

                await _dbContext.SaveChangesAsync(ct);

                return ApiResponse<bool>.Success(true, "User deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                return ApiResponse<bool>.Error(HttpStatusCode.InternalServerError, "Error deleting user.");
            }
        }


        public async Task<ApiResponse<PaginatedResult<GetUserDto>>> GetAllAsync(
        string? name = null,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default)
        {
            try
            {
                _logger.LogInformation("Fetching users with filters and pagination");

                var query = _userManager.Users
                    .Include(u => u.Person)
                    .ThenInclude(p => p.Employee)
                        .ThenInclude(e => e.Teachers)
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(u => u.Person.FullName.Contains(name));

                var totalCount = await query.CountAsync(ct);

                if (totalCount == 0)
                    return ApiResponse<PaginatedResult<GetUserDto>>
                        .Error(HttpStatusCode.NotFound, "No users found.");

                var users = await query
                    .OrderBy(u => u.Person.FullName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(ct);

                var dtos = new List<GetUserDto>();
                foreach (var user in users)
                {
                    var roles = await _userManager.GetRolesAsync(user);

                    var teacher = user.Person?.Employee?.Teachers.FirstOrDefault();
                    TeacherDto? teacherDto = null;
                    if (teacher != null)
                    {
                        teacherDto = new TeacherDto
                        {
                            TeacherId = teacher.TeacherId,
                            AmountOfMemorization = teacher.AmountOfMemorization
                        };

                        if (!roles.Contains("معلم") && !roles.Contains("معلمة"))
                            _logger.LogWarning("User {UserId} has a Teacher record but does not have a teacher role.", user.Id);
                    }
                    else
                    {
                        if (roles.Contains("معلم") || roles.Contains("معلمة"))
                            _logger.LogWarning("User {UserId} has a teacher role but no Teacher record exists.", user.Id);
                    }

                    var dto = new GetUserDto
                    {
                        Id = user.Id,
                        FullName = user.Person?.FullName,
                        PhoneNumber = user.PhoneNumber,
                        Address = user.Person?.Address,
                        IsMojaz = user.Person?.Employee?.IsMojaz ?? false,
                        Roles = roles.ToList(),
                        Teacher = teacherDto
                    };

                    dtos.Add(dto);
                }

                var paginated = PaginatedResult<GetUserDto>.Success(dtos, totalCount, page, pageSize);

                return ApiResponse<PaginatedResult<GetUserDto>>.Success(paginated, "Users retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users.");
                return ApiResponse<PaginatedResult<GetUserDto>>.Error(HttpStatusCode.InternalServerError, "Error retrieving users.");
            }
        }

        public async Task<ApiResponse<GetUserDto>> GetByIdAsync(string id, CancellationToken ct = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return ApiResponse<GetUserDto>.Error(HttpStatusCode.BadRequest, "Invalid user ID.");

                var user = await _userManager.Users
                    .Include(u => u.Person)
                        .ThenInclude(p => p.Employee)
                            .ThenInclude(e => e.Teachers)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<GetUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

                var roles = await _userManager.GetRolesAsync(user);

                var teacher = user.Person?.Employee?.Teachers.FirstOrDefault();
                TeacherDto? teacherDto = null;

                if (teacher != null)
                {
                    teacherDto = new TeacherDto
                    {
                        TeacherId = teacher.TeacherId,
                        AmountOfMemorization = teacher.AmountOfMemorization
                    };

                    if (!roles.Contains("معلم") && !roles.Contains("معلمة"))
                        _logger.LogWarning("User {UserId} has a Teacher record but does not have a teacher role.", id);
                }
                else
                {
                    if (roles.Contains("معلم") || roles.Contains("معلمة"))
                        _logger.LogWarning("User {UserId} has a teacher role but no Teacher record exists.", id);
                }

                var dto = new GetUserDto
                {
                    Id = user.Id,
                    FullName = user.Person?.FullName ?? "N/A",
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Person?.Address,
                    IsMojaz = user.Person?.Employee?.IsMojaz ?? false,
                    Roles = roles.ToList(),
                    Teacher = teacherDto
                };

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
                if (string.IsNullOrWhiteSpace(id))
                    return ApiResponse<UserDetailsDto>.Error(HttpStatusCode.BadRequest, "Invalid user ID.");

                var user = await _userManager.Users
                    .Include(u => u.Person)
                        .ThenInclude(p => p.Employee)
                            .ThenInclude(e => e.Teachers)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<UserDetailsDto>.Error(HttpStatusCode.NotFound, "User not found.");

                var roles = await _userManager.GetRolesAsync(user);

                var teacher = user.Person?.Employee?.Teachers.FirstOrDefault();
                TeacherDto? teacherDto = null;

                if (teacher != null)
                {
                    teacherDto = new TeacherDto
                    {
                        TeacherId = teacher.TeacherId,
                        AmountOfMemorization = teacher.AmountOfMemorization
                    };

                    if (!roles.Contains("معلم") && !roles.Contains("معلمة"))
                        _logger.LogWarning("User {UserId} has a Teacher record but does not have a teacher role.", id);
                }
                else
                {
                    if (roles.Contains("معلم") || roles.Contains("معلمة"))
                        _logger.LogWarning("User {UserId} has a teacher role but no Teacher record exists.", id);
                }

                var dto = new UserDetailsDto
                {
                    Id = user.Id,
                    FullName = user.Person?.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Person?.Address,
                    IsMojaz = user.Person?.Employee?.IsMojaz ?? false,
                    NationalId = user.Person?.Employee?.NationalId,
                    MaritalStatus = user.Person?.Employee?.MaritalStatus,
                    Education = user.Person?.Employee?.Education,
                    JobTitle = user.Person?.Employee?.JobTitle,
                    MemorizationLevel = user.Person?.Employee?.MemorizationLevel,
                    PassportNumber = user.Person?.Employee?.PassportNumber,
                    Roles = roles.ToList(),
                    Teacher = teacherDto
                };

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

