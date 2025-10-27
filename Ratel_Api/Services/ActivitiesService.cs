using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;

using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Services
{
    public class ActivitiesService : IActivitiesService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ActivitiesService> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ImageService _imageService;
        private string _personImagePath;


        public ActivitiesService(ApplicationDbContext context, ILogger<ActivitiesService> logger)
        {
            _context = context;
            _logger = logger;
            _pdfPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "pdfs");


        }
        public async Task<ApiResponse<List<GetActivitiesDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("جاري جلب جميع صور النشاط");


        }
        public async Task<ApiResponse<GetActivitiesDto>> AddAsync(AddActivitiesDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("جاري إضافة صورة النشاط");
            var result = new Activity
            {
                Name=dto.Name,
                Description=dto.Description,
                

            };
            foreach (var file in dto.ImageFiles)
            {
                if (file != null)
                     = await FileHelper.SaveFileAsync(dto.PdfFile, _pdfPath);
            }


            if (file.Length > FileHelper.MaxFileSizeInBytes)
                return ApiResponse<GetActivitiesDto>.Error(HttpStatusCode.BadRequest, $"حجم الملف أكبر من الحد المسموح ({FileHelper.MaxFileSizeInMB}MB)");

            var baseUrl = GetBaseUrl() ?? string.Empty;
            string imageUrl;
            try
            {
                imageUrl = await FileHelper.SaveImageAsync(file, baseUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "فشل حفظ الصورة");
                return ApiResponse<GetActivitiesDto>.Error(HttpStatusCode.InternalServerError, "فشل في حفظ الصورة");
            }

            var entity = new ActivitiesImage
            {
                ImageUrl = imageUrl,
                Caption = dto.Caption,
                UploadedAt = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            _context.ActivitiesImages.Add(entity);
            await _context.SaveChangesAsync(ct);

            var result = new GetActivitiesDto
            {
                ActivityImageId = entity.ActivityImageId,
                ImageUrl = entity.ImageUrl,
                Caption = entity.Caption,
                UploadedAt = entity.UploadedAt
            };

            return ApiResponse<GetActivitiesDto>.Success(result, "تمت إضافة الصورة بنجاح");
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



        public async Task<ApiResponse<GetActivitiesDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جاري جلب صورة النشاط بمعرف {Id}", id);

            var item = await _context.ActivitiesImages
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.ActivityImageId == id, ct);

            if (item == null)
                return ApiResponse<GetActivitiesDto>.Error(HttpStatusCode.NotFound, "الصورة غير موجودة");

            var dto = new GetActivitiesDto
            {
                ActivityImageId = item.ActivityImageId,
                ImageUrl = item.ImageUrl,
                Caption = item.Caption,
                UploadedAt = item.UploadedAt
            };

            return ApiResponse<GetActivitiesDto>.Success(dto, "تم جلب الصورة بنجاح");
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateActivitiesDto dto, CancellationToken ct = default)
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

        public Task<ApiResponse<GetActivityDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}