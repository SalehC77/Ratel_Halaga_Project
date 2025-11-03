using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Data;
using Ratel_Api.Dto.Manahj;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class ManhajService : IManhajService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ManhajService> _logger;
        private readonly string _pdfPath;
        private readonly string _imagePath;
        private readonly string _baseUrl;

        public ManhajService(ApplicationDbContext context, ILogger<ManhajService> logger,IConfiguration config)
        {
            _context = context;
            _logger = logger;

            _pdfPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "pdfs");
            _imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
            _baseUrl = config["AppSettings:BaseUrl"] ?? "https://ratil.tryasp.net/"; // e.g., https://api.ratel.com
        }

        public async Task<ApiResponse<PagedResponse<GetAllManhajDto>>> GetAllAsync(
            string? name = null,
            string? authorName = null,
            int page = 1,
            int pageSize = 10,
            CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching Manhajs with filters and pagination");

            var query = _context.Manhajs
                .AsNoTracking()
                .Include(m => m.HalaqaManhajs)
                .Include(m => m.exams)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(m => m.Name!.Contains(name));

            if (!string.IsNullOrWhiteSpace(authorName))
                query = query.Where(m => m.AuthorName!.Contains(authorName));

            var totalCount = await query.CountAsync(ct);

            if (totalCount == 0)
                return ApiResponse<PagedResponse<GetAllManhajDto>>.Error(HttpStatusCode.NotFound, "لا توجد مناهج");

            var manahjs = await query
                .OrderBy(m => m.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new GetAllManhajDto
                {
                    Name = m.Name,
                    Picture = m.Picture,
                    TargetAudionce = m.TargetAudionce,
                    AuthorName=m.AuthorName
                })
                .ToListAsync(ct);

            var paginated = PagedResponse<GetAllManhajDto>.Success(manahjs, totalCount, page, pageSize);
            return ApiResponse<PagedResponse<GetAllManhajDto>>.Success(paginated);
        }

        public async Task<ApiResponse<GetManhajDto>> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching Manhaj by ID {Id}", id);

            var manhaj = await _context.Manhajs
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ManahjID == id, ct);

            if (manhaj == null)
                return ApiResponse<GetManhajDto>.Error(HttpStatusCode.NotFound, "Manhaj not found");

            var dto = new GetManhajDto
            {
                ManhajId = manhaj.ManahjID,
                Name = manhaj.Name,
                AuthorName = manhaj.AuthorName,
                NumberOfLessons = manhaj.NumberOfLessons,
                PdfFilePath = manhaj.PdfFilePath,
                ImageUrl = manhaj.ImageUrl, 
                TargetAudionce = manhaj.TargetAudionce,
                Goals = manhaj.Goals,
            };

            return ApiResponse<GetManhajDto>.Success(dto);
        }


        public async Task<ApiResponse<DetailsManhajDto>> DetailsAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching details for Manhaj {Id}", id);

            var manhaj = await _context.Manhajs
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ManahjID == id, ct);

            if (manhaj == null)
                return ApiResponse<DetailsManhajDto>.Error(HttpStatusCode.NotFound, "Manhaj not found");

            var dto = new DetailsManhajDto
            {
                ManhajId = manhaj.ManahjID,
                Name = manhaj.Name,
                AuthorName = manhaj.AuthorName,
                NumberOfLessons = manhaj.NumberOfLessons,
                PdfFilePath = manhaj.PdfFilePath,
                TargetAudionce = manhaj.TargetAudionce,
                Goals = manhaj.Goals,

            };

            return ApiResponse<DetailsManhajDto>.Success(dto);
        }

        public async Task<ApiResponse<GetManhajDto>> AddAsync(AddManhajDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Adding new Manhaj {Name}", dto.Name);

            var manhaj = new Manhaj
            {
                Name = dto.Name,
                AuthorName = dto.AuthorName,
                TargetAudionce = dto.TargetAudionce,
                NumberOfLessons = dto.NumberOfLessons,
                Goals = dto.Goals
            };

            if (dto.PdfFile != null)
                manhaj.PdfFilePath = await FileHelper.SaveFileAsync(dto.PdfFile, _pdfPath);

            if (dto.ImageFile != null)
                manhaj.ImageUrl = await FileHelper.SaveImageAsync(dto.ImageFile, _baseUrl); // 👈 save image & get URL

            _context.Manhajs.Add(manhaj);
            await _context.SaveChangesAsync(ct);

            var result = new GetManhajDto
            {
                ManhajId = manhaj.ManahjID,
                Name = manhaj.Name,
                PdfFilePath = manhaj.PdfFilePath,
                ImageUrl = manhaj.ImageUrl, 
                AuthorName = manhaj.AuthorName,
                NumberOfLessons = manhaj.NumberOfLessons,
                TargetAudionce = manhaj.TargetAudionce,
                Goals = manhaj.Goals,
            };

            return ApiResponse<GetManhajDto>.Success(result);
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateManhajDto dto, CancellationToken ct = default)
        {
            _logger.LogInformation("Updating Manhaj {Id}", id);

            var manhaj = await _context.Manhajs.FirstOrDefaultAsync(m => m.ManahjID == id, ct);
            if (manhaj == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Manhaj not found");

            manhaj.Name = dto.Name;
            manhaj.AuthorName = dto.AuthorName;
            manhaj.NumberOfLessons = dto.NumberOfLessons;
            manhaj.Goals = dto.Goals;
            manhaj.TargetAudionce = dto.TargetAudionce;

            if (dto.PdfFile != null)
            {
                if (!string.IsNullOrEmpty(manhaj.PdfFilePath))
                    FileHelper.DeleteFile(Path.GetFileName(manhaj.PdfFilePath), _pdfPath);

                manhaj.PdfFilePath = await FileHelper.SaveFileAsync(dto.PdfFile, _pdfPath);
            }

            if (dto.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(manhaj.ImageUrl))
                    FileHelper.DeleteFile(Path.GetFileName(manhaj.ImageUrl), _imagePath);

                manhaj.ImageUrl = await FileHelper.SaveImageAsync(dto.ImageFile, _baseUrl); 
            }

            _context.Manhajs.Update(manhaj);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Manhaj updated successfully");
        }


        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting Manhaj {Id}", id);

            var manhaj = await _context.Manhajs.FirstOrDefaultAsync(m => m.ManahjID == id, ct);
            if (manhaj == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Manhaj not found");

            if (!string.IsNullOrEmpty(manhaj.PdfFilePath))
                FileHelper.DeleteFile(Path.GetFileName(manhaj.PdfFilePath), _pdfPath);


            _context.Manhajs.Remove(manhaj);
            await _context.SaveChangesAsync(ct);

            return ApiResponse<string>.Success("Manhaj deleted successfully");
        }

    }
}
