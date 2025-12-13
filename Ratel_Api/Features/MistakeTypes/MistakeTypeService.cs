using System.Net;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.Shared.Helpers;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Data;
using Ratel_Api.Shared.Entities;
using Ratel_Api.Features.MistakeTypes.MistakeTypesDto;


namespace Ratel_Api.Features.MistakeTypes
{
    public class MistakeTypeService : IMistakeTypeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MistakeTypeService> _logger;

        public MistakeTypeService(ApplicationDbContext context, ILogger<MistakeTypeService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ApiResponse<PagedResponse<GetMistakeTypeDto>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب كل أنواع الأخطاء");

            var query = _context.MistakeTypes
                .AsNoTracking()
                .Select(GetMistakeTypeDto.Selector);


            var totalCount = await query.CountAsync(ct);
            var mistakeTypes = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
            if (!mistakeTypes.Any())
            {
                return ApiResponse<PagedResponse<GetMistakeTypeDto>>
                    .Success(
                        PagedResponse<GetMistakeTypeDto>.Success(
                            new List<GetMistakeTypeDto>(),
                            0,
                            page,
                            pageSize
                        ),
                        "لم يتم العثور على أنواع الأخطاء"
                    );
            }

            var response = PagedResponse<GetMistakeTypeDto>.Success(mistakeTypes, totalCount, page, pageSize);

            return ApiResponse<PagedResponse<GetMistakeTypeDto>>.Success(
                response,
                $"تم جلب أنواع الأخطاء بنجاح. الصفحة {page} من {response.Pagination.TotalPages}.");
        }


        public async Task<ApiResponse<GetMistakeTypeDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب نوع خطاء ");
            var mistakeType = await _context.MistakeTypes
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(GetMistakeTypeDto.Selector)
                .FirstOrDefaultAsync(ct);

            if (mistakeType == null)
                return ApiResponse<GetMistakeTypeDto>.Error(HttpStatusCode.NotFound, "Mistake type not found");

            return ApiResponse<GetMistakeTypeDto>.Success(mistakeType);
        }


        public async Task<ApiResponse<GetMistakeTypeDto>> AddAsync(AddMistakeTypeDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("إضافة نوع خطاء ");


            var mistakeType = MistakeType.Create(dto);
          
            if (await _context.MistakeTypes.AnyAsync(m => m.Name == dto.Name, ct))
            {
                return ApiResponse<GetMistakeTypeDto>.Error(HttpStatusCode.BadRequest, "Mistake type with the same name already exists");
            }
            _context.MistakeTypes.Add(mistakeType);
            await _context.SaveChangesAsync(ct);

            var result = GetMistakeTypeDto.Create(mistakeType);
            return ApiResponse<GetMistakeTypeDto>.Success(result);
        }


        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateMistakeTypeDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("تحديث نوع خطاء ");
            var mistakeType = await _context.MistakeTypes.FirstOrDefaultAsync(m => m.Id == id, ct);
            if (mistakeType == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Mistake type not found");
            if (await _context.MistakeTypes.AnyAsync(m => m.Name == dto.Name, ct))
            {
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Mistake type with the same name already exists");
            }
            mistakeType.Name = dto.Name;
            _context.MistakeTypes.Update(mistakeType);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Mistake type updated successfully");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("حذف نوع خطاء ");
            var mistakeType = await _context.MistakeTypes.FirstOrDefaultAsync(m => m.Id == id, ct);
            if (mistakeType == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Mistake type not found");

            _context.MistakeTypes.Remove(mistakeType);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Mistake type deleted successfully");
        }
    }


}
