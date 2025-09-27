using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.NotificationSchedule;
using Ratel_Api.Dto.NotificationSchedules;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;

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

        public async Task<ApiResponse<GetNotificationScheduleDto>> AddAsync(AddNotificationScheduleDto dto, CancellationToken ct = default)
        {
            var schedule = new NotificationSchedule
            {
                UserId = dto.UserId,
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

        public async Task<ApiResponse<List<GetNotificationScheduleDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var schedules = await _context.NotificationSchedules
                .AsNoTracking()
                .Select(s => new GetNotificationScheduleDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    DayOfWeek = s.DayOfWeek,
                    TimeOfDay = s.TimeOfDay,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync(ct);

            if (!schedules.Any())
                return ApiResponse<List<GetNotificationScheduleDto>>.Error(HttpStatusCode.NotFound, "No notification schedules found");

            return ApiResponse<List<GetNotificationScheduleDto>>.Success(schedules);
        }

        public async Task<ApiResponse<GetNotificationScheduleDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var schedule = await _context.NotificationSchedules
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new GetNotificationScheduleDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    DayOfWeek = s.DayOfWeek,
                    TimeOfDay = s.TimeOfDay,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt
                })
                .FirstOrDefaultAsync(ct);

            if (schedule == null)
                return ApiResponse<GetNotificationScheduleDto>.Error(HttpStatusCode.NotFound, "Notification schedule not found");

            return ApiResponse<GetNotificationScheduleDto>.Success(schedule);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateNotificationScheduleDto dto, CancellationToken ct = default)
        {
            var schedule = await _context.NotificationSchedules.FindAsync(new object[] { id }, ct);
            if (schedule == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Notification schedule not found");

            schedule.DayOfWeek = dto.DayOfWeek;
            schedule.TimeOfDay = dto.TimeOfDay;
            schedule.IsActive = dto.IsActive;

            _context.NotificationSchedules.Update(schedule);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Notification schedule updated successfully");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var schedule = await _context.NotificationSchedules.FindAsync(new object[] { id }, ct);
            if (schedule == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Notification schedule not found");

            _context.NotificationSchedules.Remove(schedule);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Notification schedule deleted successfully");
        }
    }
}

