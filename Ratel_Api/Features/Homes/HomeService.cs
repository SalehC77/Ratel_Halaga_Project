using Microsoft.EntityFrameworkCore;
using Ratel_Api.Features.Homes.HomeDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Data;

namespace Ratel_Api.Features.Homes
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
            var totalStudents = await _context.Students.CountAsync(ct);

            var oneYearAgo = DateTime.UtcNow.AddYears(-1);
            var newStudents = await _context.Students
                .CountAsync(s => s.CreatedAt >= oneYearAgo, ct);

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
    }
}
