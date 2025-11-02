using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Dto.ExamType;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Activities management endpoints")]
    public class ActivitiesController : AppControllerBase
    {
        private readonly IActivitiesService _ActivitiesService;

        public ActivitiesController(IActivitiesService activities)
        {
            _ActivitiesService = activities;
        }

        [HttpGet(Activities.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all Activities", Description = "Retrieves all Activities.")]
        [ProducesResponseType(typeof(IEnumerable<GetActivitiesDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync([FromQuery] int page = 1,
            [FromQuery] int pageSize = 10, CancellationToken ct = default)
        {
            var result = await _ActivitiesService.GetAllAsync(page,pageSize,ct);
            return Response(result);
        }

        [HttpGet(Activities.GetById)]
        [SwaggerOperation(Summary = "Get Activities by ID", Description = "Retrieve a Activities by its ID.")]
        [ProducesResponseType(typeof(GetActivitiesDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("Activities ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesService.GetByIdAsync(id, ct));
        }

        [HttpPost(Activities.Add)]
        [SwaggerOperation(Summary = "Add a new Activities", Description = "Adds a new Activities.")]
        [ProducesResponseType(typeof(GetActivitiesDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("Activities data", Required = true)] AddActivitiesDto dto,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesService.AddAsync(dto, ct));
        }

        [HttpPut(Activities.Update)]
        [SwaggerOperation(Summary = "Update Activities", Description = "Updates an existing Activities.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("Activities ID to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated ActivitiesImage data", Required = true)] UpdateActivitiesDto dto,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(Activities.Delete)]
        [SwaggerOperation(Summary = "Delete Activities", Description = "Deletes a specific Activities by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("Activities ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesService.DeleteAsync(id, ct));
        }
    }
}
