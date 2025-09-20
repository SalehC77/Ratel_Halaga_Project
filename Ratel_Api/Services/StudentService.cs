using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Student;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(ApplicationDbContext context, IMapper mapper, ILogger<StudentService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<ReturnStudentDto>> AddAsync(AddStudentDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Adding new student");

            var halaqaExists = await _context.Halaqas.AnyAsync(h => h.HalaqaId == dto.HalaqaId, ct);
            if (!halaqaExists)
                return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

            int? parentId = dto.ParentId;

            if (dto.AddNewParent && dto.NewParent != null && !string.IsNullOrWhiteSpace(dto.NewParent.Name))
            {
                if (await _context.Parents.AnyAsync(p => p.Name == dto.NewParent.Name, ct))
                    return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.BadRequest, "اسم ولي الأمر موجود مسبقًا");

                var newParent = new Parent
                {
                    Name = dto.NewParent.Name,
                    //MobileNumber = dto.NewParent.MobileNumber,
                    PhoneNumber = dto.NewParent.PhoneNumber
                };

                _context.Parents.Add(newParent);
                await _context.SaveChangesAsync(ct);
                parentId = newParent.ParentId;
            }
            else if (parentId.HasValue)
            {
                var parentExists = await _context.Parents.AnyAsync(p => p.ParentId == parentId.Value, ct);
                if (!parentExists)
                    return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.NotFound, "ولي الأمر غير موجود");
            }

            var student = new Student
            {
                //Name = dto.Name,
                //BirthDate = dto.BirthDate,
                //PhoneNumber = dto.PhoneNumber,
                //Address = dto.Address,
                CurrentEducationalLevel = dto.CurrentEducationalLevel,
                EducationalQualification = dto.EducationalQualification,
                HalaqaId = dto.HalaqaId,
                ParentId = parentId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync(ct);

            var result = _mapper.Map<ReturnStudentDto>(student);
            return ApiResponse<ReturnStudentDto>.Success(result, "تمت إضافة الطالبة بنجاح");
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating student {Id}", id);

            var student = await _context.Students.FindAsync(id , ct);
            if (student == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");


            if (!await _context.Halaqas.AnyAsync(h => h.HalaqaId == dto.HalaqaId, ct))
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

            int? parentId = dto.ParentId;

            if (dto.AddNewParent && dto.NewParent != null && !string.IsNullOrWhiteSpace(dto.NewParent.Name))
            {
                if (await _context.Parents.AnyAsync(p => p.Name == dto.NewParent.Name, ct))
                    return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "اسم ولي الأمر موجود مسبقًا");

                var newParent = new Parent
                {
                    Name = dto.NewParent.Name,
                    //MobileNumber = dto.NewParent.MobileNumber,
                    PhoneNumber = dto.NewParent.PhoneNumber
                };

                _context.Parents.Add(newParent);
                await _context.SaveChangesAsync(ct);

                parentId = newParent.ParentId;
            }
            else if (parentId.HasValue)
            {
                if (!await _context.Parents.AnyAsync(p => p.ParentId == parentId.Value, ct))
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "ولي الأمر غير موجود");
            }

            _mapper.Map(dto, student);
            student.ParentId = parentId;

            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم تحديث بيانات الطالبة بنجاح");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting student {Id}", id);

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .FirstOrDefaultAsync(s => s.StudentId == id, ct);

            if (student == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");



            _context.Students.Remove(student);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("تم حذف الطالبة بنجاح");
        }

        public async Task<ApiResponse<IEnumerable<GetStudentDto>>> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all students");

            var students = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .AsNoTracking()
                .ToListAsync(ct);

            if (!students.Any())
                return ApiResponse<IEnumerable<GetStudentDto>>.Error(HttpStatusCode.NotFound, "لا توجد طالبات");

            var result = _mapper.Map<IEnumerable<GetStudentDto>>(students);
            return ApiResponse<IEnumerable<GetStudentDto>>.Success(result);
        }

        public async Task<ApiResponse<GetStudentDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching student {Id}", id);

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentId == id, ct);

            if (student == null)
                return ApiResponse<GetStudentDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            var result = _mapper.Map<GetStudentDto>(student);
            return ApiResponse<GetStudentDto>.Success(result);
        }

    }


}
