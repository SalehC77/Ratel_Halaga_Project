using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.ExamType;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Ratel_Api.Helpers;

namespace Ratel_Api.Services
{
    public class ExamTypeService : IExamTypeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ExamTypeService> _logger;

        public ExamTypeService(ApplicationDbContext context, ILogger<ExamTypeService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ApiResponse<PagedResponse<GetExamTypeDto>>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب جميع نوع الامتحان");

            var query = _context.ExamTypes
                .AsNoTracking()
                .Select(e => new GetExamTypeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Degree = e.Degree
                });

            var totalCount = await query.CountAsync(ct);
            var examTypes = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            if (!examTypes.Any())
                return ApiResponse<PagedResponse<GetExamTypeDto>>.Error(HttpStatusCode.NotFound, "لم يتم العثور على أنواع الامتحانات");

            var response = PagedResponse<GetExamTypeDto>.Success(examTypes, totalCount, page, pageSize);

            return ApiResponse<PagedResponse<GetExamTypeDto>>.Success(
                response,
                $"تم جلب أنواع الامتحانات بنجاح. الصفحة {page} من {response.Pagination.TotalPages}.");
        }

        public async Task<ApiResponse<GetExamTypeDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب نوع الامتحان ");
            var examType = await _context.ExamTypes
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new GetExamTypeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Degree = e.Degree
                })
                .FirstOrDefaultAsync(ct);

            if (examType == null)
                return ApiResponse<GetExamTypeDto>.Error(HttpStatusCode.NotFound, "لم يتم العثور على نوع الامتحان");

            return ApiResponse<GetExamTypeDto>.Success(examType, "تم جلب نوع الامتحان بنجاح");
        }


        public async Task<ApiResponse<GetExamTypeDto>> AddAsync(AddExamTypeDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("إضافة نوع الامتحان ");
            if (await _context.ExamTypes.AnyAsync(e => e.Name == dto.Name, ct))
                return ApiResponse<GetExamTypeDto>.Error(HttpStatusCode.BadRequest, "يوجد بالفعل نوع امتحان بنفس الاسم");
            var nextId = await _context.ExamTypes
               .OrderByDescending(m => m.Id)
               .Select(m => m.Id)
               .FirstOrDefaultAsync(ct) + 1;
            var examType = new ExamType
            {
                Id = nextId,
                Name = dto.Name,
                Degree = dto.Degree
            };

            _context.ExamTypes.Add(examType);
            await _context.SaveChangesAsync(ct);

            var result = new GetExamTypeDto
            {
                Id = examType.Id,
                Name = examType.Name,
                Degree = examType.Degree
            };

            return ApiResponse<GetExamTypeDto>.Success(result, "تمت إضافة نوع الامتحان بنجاح");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("حذف نوع الامتحان ");
            var examType = await _context.ExamTypes.FirstOrDefaultAsync(e => e.Id == id, ct);
            if (examType == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "لم يتم العثور على نوع الامتحان");

            // Check if any Exam references this ExamType
            bool isReferenced = await _context.Exams.AnyAsync(exam => exam.ExamTypeId == id, ct);
            if (isReferenced)
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "لا يمكن حذف نوع الامتحان لأنه مستخدم في اختبارات.");

            _context.ExamTypes.Remove(examType);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم حذف نوع الامتحان بنجاح");
        }


        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateExamTypeDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("تحديث نوع الامتحان ");
            var examType = await _context.ExamTypes.FirstOrDefaultAsync(e => e.Id == id, ct);
            if (examType == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "لم يتم العثور على نوع الامتحان");

            if (await _context.ExamTypes.AnyAsync(e => e.Name == dto.Name && e.Id != id, ct))
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "يوجد بالفعل نوع امتحان بنفس الاسم");

            examType.Name = dto.Name;
            examType.Degree = dto.Degree;

            _context.ExamTypes.Update(examType);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث نوع الامتحان بنجاح");
        }
    }
}
