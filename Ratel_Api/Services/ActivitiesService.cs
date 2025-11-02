using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Activities;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class ActivitiesService : IActivitiesService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ActivitiesService> _logger;
        private readonly string _imagePath;
        private readonly string _baseUrl = "https://yourdomain.com"; 

        public ActivitiesService(ApplicationDbContext context, ILogger<ActivitiesService> logger)
        {
            _context = context;
            _logger = logger;
            _imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "activities");
        }
        public async Task<ApiResponse<PagedResponse<GetActivitiesDto>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all Activities");

            var query = _context.Activities
                .AsNoTracking()
                .Include(a => a.Images)
                .Select(a => new GetActivitiesDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Images = a.Images.Select(i => i.ImageUrl).ToList()
                });

            var totalCount = await query.CountAsync(ct);
            var activities = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            if (!activities.Any())
                return ApiResponse<PagedResponse<GetActivitiesDto>>.Error(HttpStatusCode.NotFound, "لا توجد أنشطة");

            var response = PagedResponse<GetActivitiesDto>.Success(activities, totalCount, page, pageSize);

            return ApiResponse<PagedResponse<GetActivitiesDto>>.Success(
                response,
                $"تم استرداد الأنشطة بنجاح. الصفحة {page} من {response.Pagination.TotalPages}.");
        }


        public async Task<ApiResponse<GetActivitiesDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching Activity by ID {Id}", id);

            var activity = await _context.Activities
                .AsNoTracking()
                .Include(a => a.Images)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (activity == null)
                return ApiResponse<GetActivitiesDto>.Error(HttpStatusCode.NotFound, "النشاط غير موجود");

            
            var dto = GetActivitiesDto.FromEntity(activity);
            return ApiResponse<GetActivitiesDto>.Success(dto);
        }

        public async Task<ApiResponse<GetActivityDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default)
        {

            _logger.LogInformation("Fetching detailed Activity by ID {Id}", id);

            var activity = await _context.Activities
                .AsNoTracking()
                .Include(a => a.Images)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (activity == null)
                return ApiResponse<GetActivityDetailsDto>.Error(HttpStatusCode.NotFound, "النشاط غير موجود");

            var dto = GetActivityDetailsDto.FromEntity(activity,_imagePath);
            return ApiResponse<GetActivityDetailsDto>.Success(dto);
        }


        public async Task<ApiResponse<GetActivitiesDto>> AddAsync(AddActivitiesDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("Adding new Activity {Name}", dto.Name);

                var activity = AddActivitiesDto.ToEntity(dto);

                _context.Activities.Add(activity);
                await _context.SaveChangesAsync(ct);

                foreach (var file in dto.ImageFiles)
                {
                    var imageUrl = await FileHelper.SaveImageAsync(file, $"{_baseUrl}/uploads/activities");
                    _context.ActivitiesImages.Add(new ActivityImage
                    {
                        ActivityId = activity.Id,
                        ImageUrl = imageUrl
                    });
                }

                await _context.SaveChangesAsync(ct);

                var result = GetActivitiesDto.FromEntity(activity);
                return ApiResponse<GetActivitiesDto>.Success(result);
            });
        }


        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateActivitiesDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                _logger.LogInformation("Updating Activity {Id}", id);

                var activity = await _context.Activities
                    .Include(a => a.Images)
                    .FirstOrDefaultAsync(a => a.Id == id, ct);

                if (activity == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "النشاط غير موجود");

                activity.Name = dto.Name;
                activity.Description = dto.Description;

                if (dto.NewImages != null && dto.NewImages.Any())
                {
                    foreach (var file in dto.NewImages)
                    {
                        var imageUrl = await FileHelper.SaveImageAsync(file, $"{_baseUrl}/uploads/activities");
                        _context.ActivitiesImages.Add(new ActivityImage
                        {
                            ActivityId = activity.Id,
                            ImageUrl = imageUrl
                        });
                    }
                }

                _context.Activities.Update(activity);
                await _context.SaveChangesAsync(ct);

                return ApiResponse<string>.Success("تم تحديث النشاط بنجاح");
            });
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting Activity {Id}", id);

            var activity = await _context.Activities
                .Include(a => a.Images)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

            if (activity == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "النشاط غير موجود");

            foreach (var img in activity.Images)
            {
                FileHelper.DeleteFile(Path.GetFileName(img.ImageUrl), _imagePath);
            }

            _context.ActivitiesImages.RemoveRange(activity.Images);
            _context.Activities.Remove(activity);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم حذف النشاط بنجاح");
        }
    }
}
