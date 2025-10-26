using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Ratel_Api.Services
{
    public class ActivitiesImageService : IActivitiesImageService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ActivitiesImageService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string ImagesFolderName = "Images";

        public ActivitiesImageService(ApplicationDbContext context, ILogger<ActivitiesImageService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<GetActivitiesImageDto>> AddAsync(AddActivitiesImageDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("جاري إضافة صورة النشاط");

            var file = dto.ImageFile;
            if (file == null || file.Length == 0)
                return ApiResponse<GetActivitiesImageDto>.Error(HttpStatusCode.BadRequest, "يجب تحميل ملف صورة");

            // validate extension
            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant() ?? string.Empty;
            if (!FileHelper.AllowedExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(e => e.Trim().ToLower()).Contains(ext))
                return ApiResponse<GetActivitiesImageDto>.Error(HttpStatusCode.BadRequest, "امتداد الملف غير مدعوم");

            if (file.Length > FileHelper.MaxFileSizeInBytes)
                return ApiResponse<GetActivitiesImageDto>.Error(HttpStatusCode.BadRequest, $"حجم الملف أكبر من الحد المسموح ({FileHelper.MaxFileSizeInMB}MB)");

            var baseUrl = GetBaseUrl() ?? string.Empty;
            string imageUrl;
            try
            {
                imageUrl = await FileHelper.SaveImageAsync(file, baseUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "فشل حفظ الصورة");
                return ApiResponse<GetActivitiesImageDto>.Error(HttpStatusCode.InternalServerError, "فشل في حفظ الصورة");
            }

            var entity = new ActivitiesImage
            {
                ImageUrl = imageUrl,
                Caption = dto.Caption,
                UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            _context.ActivitiesImages.Add(entity);
            await _context.SaveChangesAsync(ct);

            var result = new GetActivitiesImageDto
            {
                ActivityImageId = entity.ActivityImageId,
                ImageUrl = entity.ImageUrl,
                Caption = entity.Caption,
                UploadedAt = entity.UploadedAt
            };

            return ApiResponse<GetActivitiesImageDto>.Success(result, "تمت إضافة الصورة بنجاح");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جاري حذف صورة النشاط بمعرف {Id}", id);

            var entity = await _context.ActivitiesImages.FirstOrDefaultAsync(a => a.ActivityImageId == id, ct);
            if (entity == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الصورة غير موجودة");

            TryDeleteLocalImage(entity.ImageUrl);

            _context.ActivitiesImages.Remove(entity);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم حذف الصورة بنجاح");
        }

        public async Task<ApiResponse<List<GetActivitiesImageDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("جاري جلب جميع صور النشاط");

            var items = await _context.ActivitiesImages
                .AsNoTracking()
                .OrderByDescending(a => a.UploadedAt)
                .Select(a => new GetActivitiesImageDto
                {
                    ActivityImageId = a.ActivityImageId,
                    ImageUrl = a.ImageUrl,
                    Caption = a.Caption,
                    UploadedAt = a.UploadedAt
                })
                .ToListAsync(ct);

            if (!items.Any())
                return ApiResponse<List<GetActivitiesImageDto>>.Error(HttpStatusCode.NotFound, "لا توجد صور");

            return ApiResponse<List<GetActivitiesImageDto>>.Success(items, "تم جلب الصور بنجاح");
        }

        public async Task<ApiResponse<GetActivitiesImageDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جاري جلب صورة النشاط بمعرف {Id}", id);

            var item = await _context.ActivitiesImages
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.ActivityImageId == id, ct);

            if (item == null)
                return ApiResponse<GetActivitiesImageDto>.Error(HttpStatusCode.NotFound, "الصورة غير موجودة");

            var dto = new GetActivitiesImageDto
            {
                ActivityImageId = item.ActivityImageId,
                ImageUrl = item.ImageUrl,
                Caption = item.Caption,
                UploadedAt = item.UploadedAt
            };

            return ApiResponse<GetActivitiesImageDto>.Success(dto, "تم جلب الصورة بنجاح");
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateActivitiesImageDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("جاري تحديث صورة النشاط بمعرف {Id}", id);

            var entity = await _context.ActivitiesImages.FirstOrDefaultAsync(a => a.ActivityImageId == id, ct);
            if (entity == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الصورة غير موجودة");

            // If new file provided, validate, save and delete old local file
            var newFile = dto.ImageFile;
            if (newFile != null && newFile.Length > 0)
            {
                var ext = Path.GetExtension(newFile.FileName)?.ToLowerInvariant() ?? string.Empty;
                if (!FileHelper.AllowedExtensions.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(e => e.Trim().ToLower()).Contains(ext))
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "امتداد الملف غير مدعوم");

                if (newFile.Length > FileHelper.MaxFileSizeInBytes)
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, $"حجم الملف أكبر من الحد المسموح ({FileHelper.MaxFileSizeInMB}MB)");

                var baseUrl = GetBaseUrl() ?? string.Empty;
                string newUrl;
                try
                {
                    newUrl = await FileHelper.SaveImageAsync(newFile, baseUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "فشل حفظ الصورة الجديدة");
                    return ApiResponse<string>.Error(HttpStatusCode.InternalServerError, "فشل في حفظ الصورة الجديدة");
                }

                TryDeleteLocalImage(entity.ImageUrl);
                entity.ImageUrl = newUrl;
            }

            // Update caption
            entity.Caption = dto.Caption;

            _context.ActivitiesImages.Update(entity);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث بيانات الصورة بنجاح");
        }

        // Helpers

        private string? GetBaseUrl()
        {
            try
            {
                var ctx = _httpContextAccessor.HttpContext;
                if (ctx == null) return null;
                var req = ctx.Request;
                if (!req.Host.HasValue) return null;
                return $"{req.Scheme}://{req.Host.Value}";
            }
            catch
            {
                return null;
            }
        }

        private void TryDeleteLocalImage(string? imageUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl)) return;

                // look for /Images/ segment and remove file if found
                var idx = imageUrl.LastIndexOf($"/{ImagesFolderName}/", StringComparison.OrdinalIgnoreCase);
                if (idx < 0) return;

                var fileName = imageUrl.Substring(idx + ImagesFolderName.Length + 2);
                if (string.IsNullOrWhiteSpace(fileName)) return;

                var imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), ImagesFolderName);
                FileHelper.DeleteFile(fileName, imagesFolder);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "فشل في حذف ملف الصورة المحلي");
            }
        }
    }
}