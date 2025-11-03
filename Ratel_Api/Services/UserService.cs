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
            IMapper mapper, ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
            _mapper = mapper;
            _dbContext = dbContext;
        }


        public async Task<ApiResponse<PagedResponse<GetUserDto>>> GetAllAsync(
            string? name = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching users with filters and pagination");

            var query = _userManager.Users
                .Include(u => u.Person)
                    .ThenInclude(p => p.Teachers) 
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(u => u.Person.FullName.Contains(name));

            var totalCount = await query.CountAsync(ct);

            if (totalCount == 0)
                return ApiResponse<PagedResponse<GetUserDto>>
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

                var teacher = user.Person?.Teachers?.FirstOrDefault();
                TeacherDto? teacherDto = null;

                if (teacher != null)
                {
                    teacherDto = new TeacherDto
                    {
                        TeacherId = teacher.TeacherId,
                        AmountOfMemorization = teacher.AmountOfMemorization,
                        JobTitle = teacher.JobTitle,
                        Education = teacher.Education,
                        Experience = teacher.Experience,
                        Courses = teacher.Courses,
                        NationalId = teacher.NationalId,
                        MaritalStatus = teacher.MaritalStatus,
                        MemorizationLevel = teacher.MemorizationLevel,
                        PassportNumber = teacher.PassportNumber,
                        IsMojaz = teacher.IsMojaz,
                       
                        
                        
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
                    IsMojaz = teacher?.IsMojaz ?? false,
                    Roles = roles.ToList(),
                    Teacher = teacherDto,
                    UserName=user.UserName
                };

                dtos.Add(dto);
            }

            var paginated = PagedResponse<GetUserDto>.Success(dtos, totalCount, page, pageSize);

            return ApiResponse<PagedResponse<GetUserDto>>.Success(paginated, "Users retrieved successfully.");
        }


        public async Task<ApiResponse<GetUserDto>> GetByIdAsync(string id, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(id))
                return ApiResponse<GetUserDto>.Error(HttpStatusCode.BadRequest, "Invalid user ID.");

            var user = await _userManager.Users
                .Include(u => u.Person)
                    .ThenInclude(p => p.Teachers) 
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id, ct);

            if (user == null)
                return ApiResponse<GetUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

            var roles = await _userManager.GetRolesAsync(user);

            var teacher = user.Person?.Teachers?.FirstOrDefault();
            TeacherDto? teacherDto = null;

            if (teacher != null)
            {
                teacherDto = new TeacherDto
                {
                    TeacherId = teacher.TeacherId,
                    AmountOfMemorization = teacher.AmountOfMemorization,
                    JobTitle = teacher.JobTitle,
                    Education = teacher.Education,
                    Experience = teacher.Experience,
                    Courses = teacher.Courses,
                    NationalId = teacher.NationalId,
                    MaritalStatus = teacher.MaritalStatus,
                    MemorizationLevel = teacher.MemorizationLevel,
                    PassportNumber = teacher.PassportNumber,
                    IsMojaz = teacher.IsMojaz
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
                FullName = user.Person?.FullName,
                UserName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Person?.Address,
                IsMojaz = teacher?.IsMojaz ?? false, 
                Roles = roles.ToList(),
                Teacher = teacherDto
            };

            return ApiResponse<GetUserDto>.Success(dto, "User retrieved successfully.");
        }


        public async Task<ApiResponse<UserDetailsDto>> DetailsAsync(string id, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(id))
                return ApiResponse<UserDetailsDto>.Error(HttpStatusCode.BadRequest, "Invalid user ID.");

            var user = await _userManager.Users
                .Include(u => u.Person)
                    .ThenInclude(p => p.Teachers)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id, ct);

            if (user == null)
                return ApiResponse<UserDetailsDto>.Error(HttpStatusCode.NotFound, "User not found.");

            var roles = await _userManager.GetRolesAsync(user);

            var teacher = user.Person?.Teachers?.FirstOrDefault();
            TeacherDto? teacherDto = null;

            if (teacher != null)
            {
                teacherDto = new TeacherDto
                {
                    TeacherId = teacher.TeacherId,
                    AmountOfMemorization = teacher.AmountOfMemorization,
                    JobTitle = teacher.JobTitle,
                    Education = teacher.Education,
                    Experience = teacher.Experience,
                    Courses = teacher.Courses,
                    NationalId = teacher.NationalId,
                    MaritalStatus = teacher.MaritalStatus,
                    MemorizationLevel = teacher.MemorizationLevel,
                    PassportNumber = teacher.PassportNumber,
                    IsMojaz = teacher.IsMojaz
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
                IsMojaz = teacher?.IsMojaz ?? false,
                NationalId = teacher?.NationalId,
                MaritalStatus = teacher?.MaritalStatus,
                Education = teacher?.Education,
                JobTitle = teacher?.JobTitle,
                MemorizationLevel = teacher?.MemorizationLevel,
                PassportNumber = teacher?.PassportNumber,
                Roles = roles.ToList(),
                Teacher = teacherDto
            };

            return ApiResponse<UserDetailsDto>.Success(dto, "User details retrieved successfully.");
        }

        public async Task<ApiResponse<ReturnUserDto>> AddAsync(AddUserDto dto, CancellationToken ct = default)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                if (dto.Password != dto.ConfirmPassword)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Passwords do not match.");

                if (await _userManager.FindByEmailAsync(dto.Email) != null)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Email already in use.");

                if (_userManager.Users.Any(u => u.PhoneNumber == dto.PhoneNumber))
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "Phone number already in use.");

                if (await _userManager.Users
                    .Include(u => u.Person)
                    .AnyAsync(u => u.Person.FullName == dto.FullName && u.UserName == dto.UserName, ct))
                {
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, "User name already in use.");
                }

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

                try
                {
                    var person = new Person
                    {
                        FullName = dto.FullName,
                        PhoneNumber = dto.PhoneNumber,
                        Address = dto.Address,
                        BirthDate = dto.BirthDate
                    };

                    var user = new AppUser
                    {
                        Email = dto.Email,
                        UserName = dto.UserName,
                        Person = person
                    };

                    var result = await _userManager.CreateAsync(user, dto.Password);
                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync(ct);
                        return ApiResponse<ReturnUserDto>.Error(
                            HttpStatusCode.BadRequest,
                            string.Join("; ", result.Errors.Select(e => e.Description))
                        );
                    }

                    if (dto.Roles?.Any() == true)
                    {
                        foreach (var role in dto.Roles)
                        {
                            if (!await _roleManager.RoleExistsAsync(role))
                            {
                                await transaction.RollbackAsync(ct);
                                return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, $"Invalid role: {role}");
                            }
                        }

                        await _userManager.AddToRolesAsync(user, dto.Roles);

                        if (dto.Roles.Contains("معلم") || dto.Roles.Contains("معلمة"))
                        {
                            var teacher = new Teacher
                            {
                                AmountOfMemorization = dto.MemorizationLevel ?? "غير محدد",
                                JobTitle = dto.JobTitle,
                                Education = dto.Education,
                                Experience = dto.Experience,
                                Courses = dto.Courses,
                                NationalId = dto.NationalId,
                                MaritalStatus = dto.MaritalStatus,
                                MemorizationLevel = dto.MemorizationLevel,
                                PassportNumber = dto.PassportNumber,
                                IsMojaz = dto.IsMojaz,
                                UserId = user.Id,
                                Person = person
                            };

                            _dbContext.Teachers.Add(teacher);
                            await _dbContext.SaveChangesAsync(ct);
                        }
                    }

                    await _dbContext.SaveChangesAsync(ct);
                    await transaction.CommitAsync(ct);

                    var roles = await _userManager.GetRolesAsync(user);
                    var returnDto = new ReturnUserDto
                    {
                        Id = user.Id,
                        FullName = person.FullName,
                        Email = user.Email,
                        UserName = user.UserName,
                        PhoneNumber = person.PhoneNumber,
                        Roles = roles.ToList()
                    };

                    if (roles.Contains("معلم") || roles.Contains("معلمة"))
                    {
                        var teacher = await _dbContext.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id, ct);
                        if (teacher != null)
                        {
                            returnDto.TeacherId = teacher.TeacherId;
                            returnDto.AmountOfMemorization = teacher.AmountOfMemorization;
                        }
                    }

                    return ApiResponse<ReturnUserDto>.Success(returnDto, "User created successfully.");
                }
                catch
                {
                    await transaction.RollbackAsync(ct);
                    throw;
                }
            });
        }




        public async Task<ApiResponse<ReturnUserDto>> UpdateAsync(string id, UpdateUserDto dto, CancellationToken ct = default)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                var user = await _userManager.Users
                    .Include(u => u.Person)
                        .ThenInclude(p => p.Teachers)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.NotFound, "User not found.");

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

                try
                {
                    user.Email = dto.Email;
                    user.UserName = dto.UserName ?? user.UserName;
                    user.PhoneNumber = dto.PhoneNumber;

                    if (user.Person != null)
                    {
                        user.Person.FullName = dto.FullName ?? user.Person.FullName;
                        user.Person.Address = dto.Address ?? user.Person.Address;
                        user.Person.BirthDate = dto.BirthDate ?? user.Person.BirthDate;
                    }

                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        await transaction.RollbackAsync(ct);
                        return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest,
                            string.Join("; ", updateResult.Errors.Select(e => e.Description)));
                    }

                    if (dto.Roles?.Any() == true)
                    {
                        foreach (var role in dto.Roles)
                        {
                            if (!await _roleManager.RoleExistsAsync(role))
                            {
                                await transaction.RollbackAsync(ct);
                                return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest, $"Invalid role: {role}");
                            }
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
                        {
                            await transaction.RollbackAsync(ct);
                            return ApiResponse<ReturnUserDto>.Error(HttpStatusCode.BadRequest,
                                string.Join("; ", passwordResult.Errors.Select(e => e.Description)));
                        }
                    }

                    var updatedRoles = await _userManager.GetRolesAsync(user);
                    var teacher = await _dbContext.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id, ct);

                    if (updatedRoles.Contains("معلم") || updatedRoles.Contains("معلمة"))
                    {
                        if (teacher == null)
                        {
                            teacher = new Teacher
                            {
                                AmountOfMemorization = dto.MemorizationLevel ?? "غير محدد",
                                JobTitle = dto.JobTitle,
                                Education = dto.Education,
                                Experience = dto.Experience,
                                Courses = dto.Courses,
                                NationalId = dto.NationalId,
                                MaritalStatus = dto.MaritalStatus,
                                MemorizationLevel = dto.MemorizationLevel,
                                PassportNumber = dto.PassportNumber,
                                IsMojaz = dto.IsMojaz,
                                UserId = user.Id,
                                PersonId = user.Person?.PersonId
                            };
                            _dbContext.Teachers.Add(teacher);
                        }
                        else
                        {
                            teacher.AmountOfMemorization = dto.MemorizationLevel ?? teacher.AmountOfMemorization;
                            teacher.JobTitle = dto.JobTitle ?? teacher.JobTitle;
                            teacher.Education = dto.Education ?? teacher.Education;
                            teacher.Experience = dto.Experience ?? teacher.Experience;
                            teacher.Courses = dto.Courses ?? teacher.Courses;
                            teacher.NationalId = dto.NationalId ?? teacher.NationalId;
                            teacher.MaritalStatus = dto.MaritalStatus ?? teacher.MaritalStatus;
                            teacher.MemorizationLevel = dto.MemorizationLevel ?? teacher.MemorizationLevel;
                            teacher.PassportNumber = dto.PassportNumber ?? teacher.PassportNumber;
                            teacher.IsMojaz = dto.IsMojaz;
                            teacher.PersonId = user.Person?.PersonId;
                        }

                        await _dbContext.SaveChangesAsync(ct);
                    }
                    else if (teacher != null)
                    {
                        _dbContext.Teachers.Remove(teacher);
                        await _dbContext.SaveChangesAsync(ct);
                    }

                    await transaction.CommitAsync(ct);

                    var returnDto = new ReturnUserDto
                    {
                        Id = user.Id,
                        FullName = user.Person?.FullName ?? string.Empty,
                        Email = user.Email,
                        UserName = user.UserName,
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
                catch
                {
                    await transaction.RollbackAsync(ct);
                    throw;
                }
            });
        }


        public async Task<ApiResponse<bool>> DeleteAsync(string id, CancellationToken ct = default)
        {
            var strategy = _dbContext.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                var user = await _userManager.Users
                    .Include(u => u.Person)
                        .ThenInclude(p => p.Teachers)
                    .FirstOrDefaultAsync(u => u.Id == id, ct);

                if (user == null)
                    return ApiResponse<bool>.Error(HttpStatusCode.NotFound, "User not found.");

                await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

                try
                {
                    if (user.Person?.Teachers != null && user.Person.Teachers.Any())
                        _dbContext.Teachers.RemoveRange(user.Person.Teachers);

                    if (user.Person != null)
                        _dbContext.People.Remove(user.Person);

                    var result = await _userManager.DeleteAsync(user);
                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync(ct);
                        return ApiResponse<bool>.Error(HttpStatusCode.BadRequest,
                            string.Join("; ", result.Errors.Select(e => e.Description)));
                    }

                    await _dbContext.SaveChangesAsync(ct);
                    await transaction.CommitAsync(ct);

                    return ApiResponse<bool>.Success(true, "User deleted successfully.");
                }
                catch
                {
                    await transaction.RollbackAsync(ct);
                    throw;
                }
            });
        }



    }
}

