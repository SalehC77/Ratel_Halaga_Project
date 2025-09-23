using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.ManahjPath;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class MemorizationPathService : IMemorizationPathService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MemorizationPathService> _logger;
        private readonly IMapper _mapper;

        public MemorizationPathService(ApplicationDbContext context, ILogger<MemorizationPathService> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<ApiResponse<GetMemorizationPathDto>> AddAsync(AddMemorizationPathDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Adding new Memorization Path");

            try
            {
                var entity = _mapper.Map<MemorizationPath>(dto);
                await _context.MemorizationPath.AddAsync(entity, ct);
                await _context.SaveChangesAsync(ct);

                var result = _mapper.Map<GetMemorizationPathDto>(entity);
                return ApiResponse<GetMemorizationPathDto>.Success(result, "Memorization Path added successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding Memorization Path");
                return ApiResponse<GetMemorizationPathDto>.Error(HttpStatusCode.BadRequest, "Failed to add Memorization Path");
            }
        }

        public async Task<ApiResponse<PaginatedResult<GetMemorizationPathDto>>> GetAllAsync(string? nameFilter, int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all Memorization Paths with filter {Filter}, page {Page}, size {PageSize}",
                nameFilter, page, pageSize);

            var query = _context.MemorizationPath.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                query = query.Where(m => m.Name.Contains(nameFilter));
            }

            var count = await query.CountAsync(ct);

            if (count == 0)
            {
                _logger.LogWarning("No Memorization Paths found");
                return ApiResponse<PaginatedResult<GetMemorizationPathDto>>
                    .Error(HttpStatusCode.NotFound, "No Memorization Paths found");
            }

            var list = await query
                .OrderBy(m => m.PathId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var result = _mapper.Map<List<GetMemorizationPathDto>>(list);

            var paginated = PaginatedResult<GetMemorizationPathDto>.Success(result, count, page, pageSize);

            return ApiResponse<PaginatedResult<GetMemorizationPathDto>>.Success(paginated);
        }

        public async Task<ApiResponse<GetMemorizationPathDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching Memorization Path {Id}", id);

            var entity = await _context.MemorizationPath.AsNoTracking().FirstOrDefaultAsync(m => m.PathId == id, ct);
            if (entity == null)
            {
                _logger.LogWarning("Memorization Path {Id} not found", id);
                return ApiResponse<GetMemorizationPathDto>.Error(HttpStatusCode.NotFound, "Memorization Path not found");
            }

            var result = _mapper.Map<GetMemorizationPathDto>(entity);
            return ApiResponse<GetMemorizationPathDto>.Success(result);
        }

        public async Task<ApiResponse<string>> UpdateAsync(UpdateMemorizationPathDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating Memorization Path {Id}", dto.PathId);

            var entity = await _context.MemorizationPath.FindAsync(new object[] { dto.PathId }, ct);
            if (entity == null)
            {
                _logger.LogWarning("Memorization Path {Id} not found", dto.PathId);
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Memorization Path not found");
            }

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Memorization Path {Id} updated successfully", dto.PathId);
            return ApiResponse<string>.Success("Memorization Path updated successfully");
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting Memorization Path {Id}", id);

            var entity = await _context.MemorizationPath.FindAsync(new object[] { id }, ct);
            if (entity == null)
            {
                _logger.LogWarning("Memorization Path {Id} not found", id);
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Memorization Path not found");
            }

            _context.MemorizationPath.Remove(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Memorization Path {Id} deleted successfully", id);
            return ApiResponse<string>.Success("Memorization Path deleted successfully");
        }

        public async Task<ApiResponse<DetailsMemorizationPathDto>> DetailsAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching details for Memorization Path {Id}", id);

            var entity = await _context.MemorizationPath
                .Include(p => p.PathHalaqaRelationships)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.PathId == id, ct);

            if (entity == null)
            {
                _logger.LogWarning("Memorization Path {Id} not found", id);
                return ApiResponse<DetailsMemorizationPathDto>.Error(HttpStatusCode.NotFound, "Memorization Path not found");
            }

            var dto = _mapper.Map<DetailsMemorizationPathDto>(entity);
            dto.HalaqaIds = entity.PathHalaqaRelationships.Select(p => p.HalaqaId).ToList();

            return ApiResponse<DetailsMemorizationPathDto>.Success(dto);
        }


    }

}
