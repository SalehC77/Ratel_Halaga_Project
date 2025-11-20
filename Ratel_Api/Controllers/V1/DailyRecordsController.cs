using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.DailyRecords;
using Ratel_Api.enums;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Daily records (memorization & review) management endpoints")]
    public class DailyRecordsController : AppControllerBase
    {
        private readonly IDailyRecordService _dailyRecordService;

        public DailyRecordsController(IDailyRecordService dailyRecordService)
        {
            _dailyRecordService = dailyRecordService;
        }

        [HttpGet(Routing.DailyRecords.GetAll)]
        [SwaggerOperation(
            Summary = "Retrieve daily records",
            Description = "Retrieves memorization, review, or both types of daily records with filters and pagination.")]
        [ProducesResponseType(typeof(IEnumerable<GetDailyRecordDto>), 200)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] DailyRecordFilterDto filter,
            CancellationToken ct = default)
        {
            var result = await _dailyRecordService.GetAllAsync(filter, ct);
            return Response(result);
        }

        [HttpGet(Routing.DailyRecords.GetById)]
        [SwaggerOperation(
            Summary = "Get a single daily record",
            Description = "Retrieve a memorization or review record by ID and type.")]
        [ProducesResponseType(typeof(GetDailyRecordDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("Record type: 1=Memorization, 2=Review", Required = true)] DailyRecordType type,
            [FromRoute, SwaggerParameter("Record ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _dailyRecordService.GetByIdAsync(id, type, ct));
        }

        [HttpPost(Routing.DailyRecords.Add)]
        [SwaggerOperation(
            Summary = "Add a daily record",
            Description = "Adds a new daily memorization or review record based on the Type field.")]
        [ProducesResponseType(typeof(GetDailyRecordDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("Daily record data (includes Type)", Required = true)] AddDailyRecordDto dto,
            CancellationToken ct = default)
        {
            return Response(await _dailyRecordService.AddAsync(dto, ct));
        }

        [HttpPut(Routing.DailyRecords.Update)]
        [SwaggerOperation(
            Summary = "Update a daily record",
            Description = "Updates an existing daily memorization or review record.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("Record type: 1=Memorization, 2=Review", Required = true)] DailyRecordType type,
            [FromRoute, SwaggerParameter("Record ID", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated record data", Required = true)] UpdateDailyRecordDto dto,
            CancellationToken ct = default)
        {
            dto.Type = type; 
            return Response(await _dailyRecordService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(Routing.DailyRecords.Delete)]
        [SwaggerOperation(
            Summary = "Delete a daily record",
            Description = "Deletes a specific daily memorization or review record by ID and type.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("Record type: 1=Memorization, 2=Review", Required = true)] DailyRecordType type,
            [FromRoute, SwaggerParameter("Record ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _dailyRecordService.DeleteAsync(id, type, ct));
        }
    }
}
