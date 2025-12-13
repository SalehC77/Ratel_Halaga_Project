using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.AppreciationGrades.AppreciationAndGradesDto;

using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Swashbuckle.AspNetCore.Annotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Ratel_Api.Features.AppreciationGrades
{
    [SwaggerTag("Appreciation grade ranges (percentage) management endpoints")]
    public class AppreciationGradesController : AppControllerBase
    {
        private readonly IAppreciationGradeService _gradeService;

        public AppreciationGradesController(IAppreciationGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        [HttpGet(Routing.AppreciationGrades.GetAll)]
        [SwaggerOperation(
            Summary = "Retrieve all appreciation grade ranges",
            Description = "Retrieves all appreciation grade ranges (global percentage scale used by memorization, review, and exams).")]
        [ProducesResponseType(typeof(IEnumerable<GetAppreciationGradeDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var result = await _gradeService.GetAllAsync(page, pageSize, ct);
            return Response(result);
        }

        [HttpGet(Routing.AppreciationGrades.GetById)]
        [SwaggerOperation(
            Summary = "Get appreciation grade range by ID",
            Description = "Retrieve a single appreciation grade range (percentage interval) by its ID.")]
        [ProducesResponseType(typeof(GetAppreciationGradeDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("Appreciation grade ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _gradeService.GetByIdAsync(id, ct));
        }

        [HttpPost(Routing.AppreciationGrades.Add)]
        [SwaggerOperation(
            Summary = "Add a new appreciation grade range",
            Description = "Adds a new percentage range (0–100) mapped to a specific Appreciation (Excellent, VeryGood, etc.).")]
        [ProducesResponseType(typeof(GetAppreciationGradeDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("Appreciation grade range data", Required = true)] AddAppreciationAndGradesDto dto,
            CancellationToken ct = default)
        {
            return Response(await _gradeService.AddAsync(dto, ct));
        }

        [HttpPut(Routing.AppreciationGrades.Update)]
        [SwaggerOperation(
            Summary = "Update appreciation grade range",
            Description = "Updates an existing appreciation grade range (percentage interval).")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("Appreciation grade ID to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated appreciation grade range data", Required = true)] UpdateAppreciationAndGradesDto dto,
            CancellationToken ct = default)
        {
            return Response(await _gradeService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(Routing.AppreciationGrades.Delete)]
        [SwaggerOperation(
            Summary = "Delete appreciation grade range",
            Description = "Deletes a specific appreciation grade range by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("Appreciation grade ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _gradeService.DeleteAsync(id, ct));
        }
    }
}
