using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.ExamType;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net;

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

        public async Task<ApiResponse<List<GetExamTypeDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("جلب جميع نوع الامتحان ");
            var examTypes = await _context.ExamTypes
                .AsNoTracking()
                .Select(e => new GetExamTypeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Degree = e.Degree
                })
                .ToListAsync(ct);

            if (!examTypes.Any())
                return ApiResponse<List<GetExamTypeDto>>.Error(HttpStatusCode.NotFound, "لم يتم العثور على أنواع الامتحانات");

            return ApiResponse<List<GetExamTypeDto>>.Success(examTypes, "تم جلب أنواع الامتحانات بنجاح");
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
