using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.MistakeType;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.MistakeType;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;


namespace Ratel_Api.Services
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

        public async Task<ApiResponse<GetMistakeTypeDto>> AddAsync(AddMistakeTypeDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("إضافة نوع خطاء ");
            var nextId = await _context.MistakeTypes
               .OrderByDescending(m => m.Id)
               .Select(m => m.Id)
               .FirstOrDefaultAsync(ct) + 1;

            var mistakeType = new MistakeType
            {
                Id = nextId, 
                Name = dto.Name,
                Degree = dto.Degree
            };
            if (await _context.MistakeTypes.AnyAsync(m => m.Name == dto.Name, ct))
            {
                return ApiResponse<GetMistakeTypeDto>.Error(HttpStatusCode.BadRequest, "Mistake type with the same name already exists");
            }
            _context.MistakeTypes.Add(mistakeType);
            await _context.SaveChangesAsync(ct);

            var result = new GetMistakeTypeDto { Id = mistakeType.Id, Name = mistakeType.Name ,Degree = mistakeType.Degree };
            return ApiResponse<GetMistakeTypeDto>.Success(result);
        }

        public async Task<ApiResponse<List<GetMistakeTypeDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("جلب كل أنواع الأخطاء ");
            var mistakeTypes = await _context.MistakeTypes
                .AsNoTracking()
                .Select(m => new GetMistakeTypeDto { Id = m.Id, Name = m.Name , Degree = m.Degree })
                .ToListAsync(ct);

            if (!mistakeTypes.Any())
                return ApiResponse<List<GetMistakeTypeDto>>.Error(HttpStatusCode.NotFound, "No mistake types found");

            return ApiResponse<List<GetMistakeTypeDto>>.Success(mistakeTypes);
        }

        public async Task<ApiResponse<GetMistakeTypeDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب نوع خطاء ");
            var mistakeType = await _context.MistakeTypes
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new GetMistakeTypeDto { Id = m.Id, Name = m.Name , Degree = m.Degree })
                .FirstOrDefaultAsync(ct);

            if (mistakeType == null)
                return ApiResponse<GetMistakeTypeDto>.Error(HttpStatusCode.NotFound, "Mistake type not found");

            return ApiResponse<GetMistakeTypeDto>.Success(mistakeType);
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
