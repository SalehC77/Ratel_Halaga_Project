using AutoMapper;
using Microsoft.EntityFrameworkCore;

using Ratel_Api.Dto.StudentsDto;
using Ratel_Api.Features.Manhaj.ManahjDto;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Shared.Data;
using Ratel_Api.Shared.Entities;
using Ratel_Api.Shared.enums;
using Ratel_Api.Shared.Helpers;
using System.Net;

namespace Ratel_Api.Features.Students
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentService> _logger;

        public StudentService(ApplicationDbContext context, ILogger<StudentService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ApiResponse<PagedResponse<GetStudentDto>>> GetAllAsync(
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default)
        {
            _logger.LogInformation(" جلب جميع الطلاب (Page {Page}, Size {Size})", page, pageSize);

            var query = _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .Include(s => s.Person)
                .AsNoTracking();

            int totalItems = await query.CountAsync(ct);

            if (totalItems == 0)
            {
                return ApiResponse<PagedResponse<GetStudentDto>>
                    .Success(
                        PagedResponse<GetStudentDto>.Success(
                            new List<GetStudentDto>(),
                            0,
                            page,
                            pageSize
                        ),
                        "لا توجد طالبات"
                    );
            }

            var students = await query
                .OrderBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtoList = GetStudentDto.CreateList(students);

            var pagedResponse = PagedResponse<GetStudentDto>.Success(
                data: dtoList,
                totalItems: totalItems,
                page: page,
                pageSize: pageSize
            );

            return ApiResponse<PagedResponse<GetStudentDto>>
                .Success(pagedResponse, "تم جلب الطالبات بنجاح");
        }


        public async Task<ApiResponse<GetStudentDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("جلب الطالب {Id}", id);

            var student = await _context.Students
                .Include(s => s.Halaqa)
                .Include(s => s.Parent)
                .Include(s => s.Person)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, ct);

            if (student == null)
                return ApiResponse<GetStudentDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            var result = GetStudentDto.Create(student);
            return ApiResponse<GetStudentDto>.Success(result, "تم جلب الطالبة بنجاح  ");
        }
        public async Task<ApiResponse<StudentDetailsDto>> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching detailed info for student {Id}", id);

            var student = await _context.Students
                .Include(s => s.Parent)
                .Include(s => s.Person)
                .Include(s => s.Halaqa)
                .Include(s => s.Manhajs)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id, ct);

            if (student == null)
                return ApiResponse<StudentDetailsDto>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

            var totalSessions = await _context.StudentAttendances
                .Where(a => a.Id == student.Id)
                .Select(a => a.date)
                .Distinct()
                .CountAsync(ct);

            var presents = await _context.StudentAttendances
                .Where(a => a.StudentId == id && a.AttendanceStatus == AttendanceStatus.Present)
                .CountAsync(ct);

            var attendanceRate = totalSessions > 0
                ? Math.Round((double)presents * 100 / totalSessions, 2)
                : 0;

            var memStats = await _context.DailyMemorizations
              .Where(m => m.StudentId == id)
              .GroupBy(_ => 1) 
              .Select(g => new
              {
                  AvgScore = g.Average(m => (double)m.FinalScore),
                  TotalPages = g.Sum(m => m.ToNumber - m.FromNumber + 1)
              })
              .FirstOrDefaultAsync(ct);

            var reviewStats = await _context.DailyReviews
                .Where(r => r.Id == id)
                .GroupBy(r => r.Id)
                .Select(g => new
                {
                    AvgGrade = g.Average(r => (double?)r.FinalScore) ?? 0,
                    TotalVerses = g.Sum(r => r.ToNumber - r.FromNumber + 1)
                })
                .FirstOrDefaultAsync(ct);

            double memorizationAndReviewRating = 0;
            if (memStats != null || reviewStats != null)
            {
                var avgMemGrade = memStats?.AvgScore ?? 0;
                var avgRevGrade = reviewStats?.AvgGrade ?? 0;

                memorizationAndReviewRating = Math.Round(
                    avgMemGrade * 0.6 + avgRevGrade * 0.4, 2);
            }

            var manahjs = student.Manhajs.Select(m => new GetManhajDto
            {
                ManhajId = m.Id,
                Name = m.Name,
                NumberOfLessons = m.NumberOfLessons,
                Goals = m.Goals,
                AuthorName = m.AuthorName,
                TargetAudionce = m.TargetAudionce,
                PdfFilePath = m.PdfFilePath
            });

            var dto = StudentDetailsDto.Create(student, attendanceRate, memorizationAndReviewRating);

            _logger.LogInformation("Student details fetched successfully for {Id}", id);
            return ApiResponse<StudentDetailsDto>.Success(dto, "تم جلب تفاصيل الطالبة بنجاح");
        }

        public async Task<ApiResponse<ReturnStudentDto>> AddAsync(AddStudentDto dto, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    _logger.LogInformation("إضافة طالب جديد");

                    var halaqa = await _context.Halaqas
                        .FirstOrDefaultAsync(h => h.Id == dto.HalaqaId, ct);

                    if (halaqa == null)
                        return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

                    int? Id = dto.ParentId;
                    Parent? newParent = null;

                    // Add new parent
                    if (dto.AddNewParent && dto.NewParent != null && !string.IsNullOrWhiteSpace(dto.NewParent.Name))
                    {
                        bool parentNameExists = await _context.Parents
                            .AnyAsync(p => p.Name == dto.NewParent.Name, ct);

                        if (parentNameExists)
                            return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.BadRequest, "اسم ولي الأمر موجود مسبقًا");

                        newParent = Parent.Create(dto.NewParent);
                        _context.Parents.Add(newParent);
                        await _context.SaveChangesAsync(ct);

                        Id = newParent.Id;
                    }
                    else if (Id.HasValue)
                    {
                        bool parentExists = await _context.Parents
                            .AnyAsync(p => p.Id == Id.Value, ct);

                        if (!parentExists)
                            return ApiResponse<ReturnStudentDto>.Error(HttpStatusCode.NotFound, "ولي الأمر غير موجود");
                    }

                    var student = Student.Create(dto, Id);
                    student.Halaqa = halaqa;

                    _context.People.Add(student.Person);
                    _context.Students.Add(student);

                    await _context.SaveChangesAsync(ct);

                    var result = GetStudentDto.Create<ReturnStudentDto>(student);

                    await transaction.CommitAsync(ct);

                    return ApiResponse<ReturnStudentDto>.Success(result, "تمت إضافة الطالبة بنجاح");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogError(ex, "Error adding new student");

                    return ApiResponse<ReturnStudentDto>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء إضافة الطالبة"
                    );
                }
            });
        }



        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto dto, CancellationToken ct = default)
        {


            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    _logger.LogInformation("تحديث الطالب {Id}", id);

                    var student = await _context.Students
                        .Include(s => s.Parent)
                        .Include(s => s.Person)
                        .Include(s => s.Halaqa)
                        .FirstOrDefaultAsync(s => s.Id == id, ct);

                    if (student == null)
                        return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

                    var oldParent = student.Parent;

                    if (!await _context.Halaqas.AnyAsync(h => h.Id == dto.HalaqaId, ct))
                        return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الحلقة غير موجودة");

                    int? Id = dto.ParentId;

                    if (dto.AddNewParent && dto.NewParent != null && !string.IsNullOrWhiteSpace(dto.NewParent.Name))
                    {
                        if (await _context.Parents.AnyAsync(p => p.Name == dto.NewParent.Name, ct))
                            return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "اسم ولي الأمر موجود مسبقًا");

                        var newParent = new Parent
                        {
                            Name = dto.NewParent.Name,
                            PhoneNumber = dto.NewParent.PhoneNumber
                        };

                        _context.Parents.Add(newParent);
                        await _context.SaveChangesAsync(ct);

                        Id = newParent.Id;
                    }
                    else if (Id.HasValue)
                    {
                        if (!await _context.Parents.AnyAsync(p => p.Id == Id.Value, ct))
                            return ApiResponse<string>.Error(HttpStatusCode.NotFound, "ولي الأمر غير موجود");
                    }

                    student.Update(dto, Id);

                    await _context.SaveChangesAsync(ct);

                    if (oldParent != null)
                    {
                        bool oldParentHasOtherStudents =
                            await _context.Students.AnyAsync(s => s.ParentId == oldParent.Id, ct);

                        if (!oldParentHasOtherStudents)
                        {
                            _context.Parents.Remove(oldParent);
                            await _context.SaveChangesAsync(ct);
                        }
                    }

                    await transaction.CommitAsync(ct);

                    return ApiResponse<string>.Success("تم تحديث بيانات الطالبة بنجاح");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogError(ex, "Error updating student {Id}", id);

                    return ApiResponse<string>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء تحديث بيانات الطالبة"
                    );
                }
            });

        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync(ct);

                try
                {
                    _logger.LogInformation("حذف الطالب {Id}، وربما ولي الأمر", id);

                    var student = await _context.Students
                        .Include(s => s.Halaqa)
                        .Include(s => s.Person)
                        .Include(s => s.Parent)
                        .FirstOrDefaultAsync(s => s.Id == id, ct);

                    if (student == null)
                        return ApiResponse<string>.Error(HttpStatusCode.NotFound, "الطالبة غير موجودة");

                  

                    var parent = student.Parent;

                    _context.Students.Remove(student);
                    await _context.SaveChangesAsync(ct);

                    if (parent != null)
                    {
                        bool parentHasOtherStudents = await _context.Students
                            .AnyAsync(s => s.ParentId == parent.Id, ct);

                        if (!parentHasOtherStudents)
                        {
                            _context.Parents.Remove(parent);
                            await _context.SaveChangesAsync(ct);

                            await transaction.CommitAsync(ct);

                            return ApiResponse<string>.Success("تم حذف الطالبة وولي الأمر بنجاح");
                        }
                    }

                    await transaction.CommitAsync(ct);

                    return ApiResponse<string>.Success("تم حذف الطالبة فقط بنجاح");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(ct);
                    _logger.LogError(ex, "Error while deleting student {Id}", id);

                    return ApiResponse<string>.Error(
                        HttpStatusCode.InternalServerError,
                        "حدث خطأ أثناء عملية الحذف"
                    );
                }
            });
        }







    }


}
