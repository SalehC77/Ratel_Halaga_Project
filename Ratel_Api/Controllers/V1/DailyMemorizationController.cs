using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.DailyMemorization;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Manage Daily Memorization Records")]
    public class DailyMemorizationController : AppControllerBase
    {
        private readonly IDailyMemorizationService _dailyMemorizationService;

        public DailyMemorizationController(IDailyMemorizationService dailyMemorizationService)
        {
            _dailyMemorizationService = dailyMemorizationService;
        }

        // --------------------- Add ---------------------
        [HttpPost(Routing.DailyMemorizationRouting.Add)]
        [SwaggerOperation(
            Summary = "Add a new student memorization record",
            Description = "Creates a new daily memorization record for a specific student.")]
        [ProducesResponseType(typeof(DailyMemorization), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("Memorization data to add", Required = true)] AddDailyMemorizationDto dailyMemorizationDto,
            CancellationToken ct = default)
        {
            var result = await _dailyMemorizationService.AddAsync(dailyMemorizationDto, ct);
            return Response(result);
        }

        // --------------------- Update ---------------------
        [HttpPut(Routing.DailyMemorizationRouting.Update)]
        [SwaggerOperation(
            Summary = "Update a student memorization record",
            Description = "Updates an existing daily memorization record for a specific student.")]
        [ProducesResponseType(typeof(DailyMemorization), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(
            [FromBody, SwaggerParameter("Updated memorization data", Required = true)] UpdateDailyMemorizationDto dailyMemorizationDto,
            CancellationToken ct = default)
        {
            var result = await _dailyMemorizationService.UpdateAsync(dailyMemorizationDto, ct);
            return Response(result);
        }

        // --------------------- Delete ---------------------
        [HttpDelete(Routing.DailyMemorizationRouting.Delete)]
        [SwaggerOperation(
            Summary = "Delete a student memorization record",
            Description = "Deletes a specific daily memorization record by its ID.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("ID of the memorization record to delete", Required = true)] int dailyMemorizationId,
            CancellationToken ct = default)
        {
            var result = await _dailyMemorizationService.DeleteAsync(dailyMemorizationId, ct);
            return Response(result);
        }

        // --------------------- Get All ---------------------
        [HttpGet(Routing.DailyMemorizationRouting.Get)]
        [SwaggerOperation(
            Summary = "Get all memorization records for a student",
            Description = "Retrieves all daily memorization records for a specific student with pagination.")]
        [ProducesResponseType(typeof(IEnumerable<ShowDailyMemorizationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery, SwaggerParameter("ID of the student", Required = true)] int studentId,
            [FromQuery, SwaggerParameter("Page number (default: 1)")] int page = 1,
            [FromQuery, SwaggerParameter("Page size (default: 10)")] int pageSize = 10,
            CancellationToken ct = default)
        {
            var result = await _dailyMemorizationService.GetAllAsync(studentId, page, pageSize, ct);
            return Response(result);
        }

        // --------------------- Get Last ---------------------
        [HttpGet(Routing.DailyMemorizationRouting.GetLast)]
        [SwaggerOperation(
            Summary = "Get last memorization records for a student",
            Description = "Retrieves the most recent memorization records for a specific student. You can specify how many records to fetch.")]
        [ProducesResponseType(typeof(IEnumerable<ShowDailyMemorizationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLastMemorizationAsync(
            [FromQuery, SwaggerParameter("ID of the student", Required = true)] int studentId,
            [FromQuery, SwaggerParameter("Number of last records to fetch (default: 1)")] int count = 1,
            CancellationToken ct = default)
        {
            var result = await _dailyMemorizationService.GetLastMemorizationAsync(studentId, count, ct);
            return Response(result);
        }
    }
}
