using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.AppreciationAndGradesDto;
using Ratel_Api.Interfaces;
using Ratel_Api.Migrations;
using Swashbuckle.AspNetCore.Annotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Appreciation and Grades management endpoints")]
    public class AppreciationAndGradesController : AppControllerBase
    {
        private readonly IAppreciationAndGradesService _service;
        private readonly ILogger<AppreciationAndGradesController> _logger;

        public AppreciationAndGradesController(IAppreciationAndGradesService service, ILogger<AppreciationAndGradesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet(AppreciationAndGradesRouting.Get)]
        [SwaggerOperation(Summary = "Retrieve all Appreciation and Grades", Description = "Retrieves all Appreciation and Grades records.")]
        [ProducesResponseType(typeof(IEnumerable<GetAppreciationAndGradesDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching all AppreciationAndGrades records");
            var result = await _service.GetAppreciationAndGradesAsync(ct);
            return Response(result);
        }

        [HttpGet(AppreciationAndGradesRouting.GetById)]
        [SwaggerOperation(Summary = "Get Appreciation and Grades by ID", Description = "Retrieve a specific Appreciation and Grades record by its ID.")]
        [ProducesResponseType(typeof(GetAppreciationAndGradesDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("AppreciationAndGrades ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            _logger.LogInformation("Fetching AppreciationAndGrades record with ID {Id}", id);
            return Response(await _service.GetAppreciationAndGradesByIdAsync(id, ct));
        }

        [HttpPost(AppreciationAndGradesRouting.Add)]
        [SwaggerOperation(Summary = "Add new Appreciation and Grades", Description = "Creates a new Appreciation and Grades record.")]
        [ProducesResponseType(typeof(AddAppreciationAndGradesDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("AppreciationAndGrades data", Required = true)] AddAppreciationAndGradesDto dto,
            CancellationToken ct = default)
        {
            _logger.LogInformation("Adding new AppreciationAndGrades record");
            return Response(await _service.AddAppreciationAndGradesAsync(dto, ct));
        }

        [HttpPut(AppreciationAndGradesRouting.Update)]
        [SwaggerOperation(Summary = "Update Appreciation and Grades", Description = "Updates an existing Appreciation and Grades record.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("AppreciationAndGrades ID to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated AppreciationAndGrades data", Required = true)] GetAppreciationAndGradesDto dto,
            CancellationToken ct = default)
        {
            _logger.LogInformation("Updating AppreciationAndGrades record with ID {Id}", id);
            dto.ID = id; // ensure ID consistency
            return Response(await _service.UpdateAppreciationAndGradesByIdAsync(dto, ct));
        }

        [HttpDelete(AppreciationAndGradesRouting.Delete)]
        [SwaggerOperation(Summary = "Delete Appreciation and Grades", Description = "Deletes a specific Appreciation and Grades record by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("AppreciationAndGrades ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            _logger.LogInformation("Deleting AppreciationAndGrades record with ID {Id}", id);
            return Response(await _service.DeleteAppreciationAndGradesByIdAsync(id, ct));
        }
    }
}
