using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Center;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class CenterService : ICenterService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CenterService> _logger;

        public CenterService(ApplicationDbContext context, ILogger<CenterService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<string>> AddAsync(AddCenterDto dto, CancellationToken ct = default)
        {
            try
            {
                bool exists = await _context.CenterRequests
                    .AnyAsync(c => c.CenterName == dto.CenterName, ct);

                if (exists)
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "المركز موجود بالفعل.");

                var center = new CenterRequest
                {
                    CenterName = dto.CenterName,
                    LogoUrl = dto.LogoUrl,
                    BrandColors = dto.BrandColors,
                    Overview = dto.Overview,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email,
                    Status = CenterRequest.CenterRequestStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.CenterRequests.AddAsync(center, ct);
                await _context.SaveChangesAsync(ct);

                return ApiResponse<string>.Success("تم إضافة المركز بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding center");
                return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "حدث خطأ أثناء إضافة المركز.");
            }
        }
    }
}
