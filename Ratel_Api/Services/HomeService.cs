using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Home;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeService> _logger;

        public HomeService(ApplicationDbContext context, ILogger<HomeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<HomeSummaryDto>> GetSummaryAsync(CancellationToken ct = default)
        {
            try
            {
                var totalStudents = await _context.Students.CountAsync(ct);

                var newStudents = await _context.Students
                  .CountAsync(s => s.CreatedAt >= DateTime.UtcNow.AddMonths(-1), ct);

                var completedQuran = await _context.Students
                    .CountAsync(s => s.CurrentMemorizedJuz >= 30, ct);

                var totalTeachers = await _context.Teachers.CountAsync(ct);
                var totalHalaqat = await _context.Halaqas.CountAsync(ct);
                var totalActivities = await _context.Activities.CountAsync(ct);

                var summary = new HomeSummaryDto
                {
                    TotalStudents = totalStudents,
                    NewStudents = newStudents,
                    CompletedQuranStudents = completedQuran,
                    TotalTeachers = totalTeachers,
                    TotalHalaqat = totalHalaqat,
                    TotalActivities = totalActivities
                };

                return ApiResponse<HomeSummaryDto>.Success(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching home summary");
                return ApiResponse<HomeSummaryDto>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء جلب البيانات.");
            }
        }
    }
}
