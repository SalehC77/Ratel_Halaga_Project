using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.NotificationSchedule;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;
using System.Security.Claims;

namespace Ratel_Api.Services
{
    public class NotificationScheduleService : INotificationScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<NotificationScheduleService> _logger;

        public NotificationScheduleService(ApplicationDbContext context, ILogger<NotificationScheduleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<GetNotificationScheduleDto>> AddAsync(AddNotificationScheduleDto dto, ClaimsPrincipal user, CancellationToken ct = default)
        {
            if (user == null || !user.Identity!.IsAuthenticated)
                return ApiResponse<GetNotificationScheduleDto>.Error(HttpStatusCode.BadRequest, "User is not authenticated.");

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return ApiResponse<GetNotificationScheduleDto>.Error(HttpStatusCode.BadRequest, "Invalid user.");

            var managerExists = await _context.Users.AsNoTracking().AnyAsync(u => u.Id == userIdClaim, ct);
            if (!managerExists)
                return ApiResponse<GetNotificationScheduleDto>.Error(HttpStatusCode.BadRequest, "Manager not found.");

            var existingSchedule = await _context.NotificationSchedules.FirstOrDefaultAsync(ct);
            if (existingSchedule != null)
                return ApiResponse<GetNotificationScheduleDto>.Error(HttpStatusCode.BadRequest, "A schedule already exists. Delete it before adding a new one.");

            var schedule = new NotificationSchedule
            {
                UserId = userIdClaim,
                DayOfWeek = dto.DayOfWeek,
                TimeOfDay = dto.TimeOfDay,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.NotificationSchedules.Add(schedule);
            await _context.SaveChangesAsync(ct);

            var result = new GetNotificationScheduleDto
            {
                Id = schedule.Id,
                UserId = schedule.UserId,
                DayOfWeek = schedule.DayOfWeek,
                TimeOfDay = schedule.TimeOfDay,
                IsActive = schedule.IsActive,
                CreatedAt = schedule.CreatedAt
            };

            return ApiResponse<GetNotificationScheduleDto>.Success(result);
        }

        public async Task<ApiResponse<GetNotificationScheduleDto>> GetCurrentAsync(CancellationToken ct = default)
        {
            var schedule = await _context.NotificationSchedules.AsNoTracking().FirstOrDefaultAsync(ct);
            if (schedule == null)
                return ApiResponse<GetNotificationScheduleDto>.Error(HttpStatusCode.NotFound, "No schedule found");

            var result = new GetNotificationScheduleDto
            {
                Id = schedule.Id,
                UserId = schedule.UserId,
                DayOfWeek = schedule.DayOfWeek,
                TimeOfDay = schedule.TimeOfDay,
                IsActive = schedule.IsActive,
                CreatedAt = schedule.CreatedAt
            };

            return ApiResponse<GetNotificationScheduleDto>.Success(result);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateNotificationScheduleDto dto, CancellationToken ct = default)
        {
            var schedule = await _context.NotificationSchedules.FindAsync(new object[] { id }, ct);
            if (schedule == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Schedule not found");

            schedule.DayOfWeek = dto.DayOfWeek;
            schedule.TimeOfDay = dto.TimeOfDay;
            schedule.IsActive = dto.IsActive;

            _context.NotificationSchedules.Update(schedule);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Schedule updated successfully");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var schedule = await _context.NotificationSchedules.FindAsync(new object[] { id }, ct);
            if (schedule == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Schedule not found");

            _context.NotificationSchedules.Remove(schedule);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Schedule deleted successfully");
        }
    }
}
