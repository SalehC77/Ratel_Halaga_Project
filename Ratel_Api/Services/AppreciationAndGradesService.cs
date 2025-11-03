using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.AppreciationAndGradesDto;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using Ratel_Api.Helpers;
using System.Net;

namespace Ratel_Api.Services
{
    public class AppreciationAndGradesService : IAppreciationAndGradesService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AppreciationAndGradesService> _logger;

        public AppreciationAndGradesService(ApplicationDbContext context, ILogger<AppreciationAndGradesService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<AddAppreciationAndGradesDto>> AddAppreciationAndGradesAsync(AddAppreciationAndGradesDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Adding new AppreciationAndGrades record");

            if (dto == null)
                return ApiResponse<AddAppreciationAndGradesDto>.Error(HttpStatusCode.BadRequest, "Invalid data");

            
                ct.ThrowIfCancellationRequested();

                var exists = await _context.AppreciationAndGrades
                    .AnyAsync(x => x.AppreciationID == dto.AppreciationID
                                && x.GradeTypeID == dto.GradeTypeID, ct);

                if (exists)
                    return ApiResponse<AddAppreciationAndGradesDto>.Error(HttpStatusCode.Conflict, "This record already exists");

                var entity = new AppreciationAndGrades
                {
                    AppreciationID = dto.AppreciationID,
                    GradeTypeID = dto.GradeTypeID,
                    MinimumScore = dto.MinimumScore,
                    MaximumScore = dto.MaximumScore
                };

                await _context.AppreciationAndGrades.AddAsync(entity, ct);
                await _context.SaveChangesAsync(ct);

                return ApiResponse<AddAppreciationAndGradesDto>.Success(dto, "AppreciationAndGrades added successfully");
           
        }

        public async Task<ApiResponse<IEnumerable<GetAppreciationAndGradesDto>>> GetAppreciationAndGradesAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all AppreciationAndGrades records");

           
            ct.ThrowIfCancellationRequested();

            var data = await _context.AppreciationAndGrades
                .AsNoTracking()
                .Include(a => a.Appreciation)
                .Include(a => a.GradesType)
                .Select(x => new GetAppreciationAndGradesDto
                {
                    ID = x.ID,
                    AppreciationID = x.AppreciationID,
                    GradeTypeID = x.GradeTypeID,
                    MinimumScore = x.MinimumScore,
                    MaximumScore = x.MaximumScore
                })
                .ToListAsync(ct);

            if (data == null || !data.Any())
                return ApiResponse<IEnumerable<GetAppreciationAndGradesDto>>.Error(HttpStatusCode.NotFound, "No records found");

           
            return ApiResponse<IEnumerable<GetAppreciationAndGradesDto>>.Success(data, "Fetched successfully");
        
        }

        public async Task<ApiResponse<GetAppreciationAndGradesDto>> GetAppreciationAndGradesByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching AppreciationAndGrades by ID {Id}", id);

            if (id <= 0)
                return ApiResponse<GetAppreciationAndGradesDto>.Error(HttpStatusCode.BadRequest, "Invalid ID");

           
                ct.ThrowIfCancellationRequested();

                var entity = await _context.AppreciationAndGrades
                    .AsNoTracking()
                    .Include(a => a.Appreciation)
                    .Include(a => a.GradesType)
                    .FirstOrDefaultAsync(x => x.ID == id, ct);

                if (entity == null)
                    return ApiResponse<GetAppreciationAndGradesDto>.Error(HttpStatusCode.NotFound, "Record not found");

                var dto = new GetAppreciationAndGradesDto
                {
                    ID = entity.ID,
                    AppreciationID = entity.AppreciationID,
                    GradeTypeID = entity.GradeTypeID,
                    MinimumScore = entity.MinimumScore,
                    MaximumScore = entity.MaximumScore
                };

                return ApiResponse<GetAppreciationAndGradesDto>.Success(dto, "Fetched successfully");
           
        }

        public async Task<ApiResponse<GetAppreciationAndGradesDto>> UpdateAppreciationAndGradesByIdAsync(GetAppreciationAndGradesDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating AppreciationAndGrades record {Id}", dto.ID);

            if (dto == null || dto.ID <= 0)
                return ApiResponse<GetAppreciationAndGradesDto>.Error(HttpStatusCode.BadRequest, "Invalid data");

           
                ct.ThrowIfCancellationRequested();

                var entity = await _context.AppreciationAndGrades.FirstOrDefaultAsync(x => x.ID == dto.ID, ct);
                if (entity == null)
                    return ApiResponse<GetAppreciationAndGradesDto>.Error(HttpStatusCode.NotFound, "Record not found");

                entity.AppreciationID = dto.AppreciationID;
                entity.GradeTypeID = dto.GradeTypeID;
                entity.MinimumScore = dto.MinimumScore;
                entity.MaximumScore = dto.MaximumScore;

                await _context.SaveChangesAsync(ct);

                return ApiResponse<GetAppreciationAndGradesDto>.Success(dto, "Record updated successfully");
           
        }

        public async Task<ApiResponse<string>> DeleteAppreciationAndGradesByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting AppreciationAndGrades record {Id}", id);

            if (id <= 0)
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Invalid ID");

         
                ct.ThrowIfCancellationRequested();

                var entity = await _context.AppreciationAndGrades.FirstOrDefaultAsync(x => x.ID == id, ct);
                if (entity == null)
                    return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Record not found");

                _context.AppreciationAndGrades.Remove(entity);
                await _context.SaveChangesAsync(ct);

                return ApiResponse<string>.Success("Record deleted successfully");
        }
    }
}
