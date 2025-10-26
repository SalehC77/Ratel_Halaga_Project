using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.ActivitiesImage;
using Ratel_Api.Dto.ExamType;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("ActivitiesImage management endpoints")]
    public class ActivitiesImageController : AppControllerBase
    {
        private readonly IActivitiesImageService _ActivitiesImageService;

        public ActivitiesImageController(IActivitiesImageService examTypeService)
        {
            _ActivitiesImageService = examTypeService;
        }

        [HttpGet(ActivitiesImage.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all ActivitiesImages", Description = "Retrieves all ActivitiesImages.")]
        [ProducesResponseType(typeof(IEnumerable<GetActivitiesImageDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync(CancellationToken ct = default)
        {
            var result = await _ActivitiesImageService.GetAllAsync(ct);
            return Response(result);
        }

        [HttpGet(ActivitiesImage.GetById)]
        [SwaggerOperation(Summary = "Get ActivitiesImage by ID", Description = "Retrieve a ActivitiesImage by its ID.")]
        [ProducesResponseType(typeof(GetActivitiesImageDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("ActivitiesImage ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesImageService.GetByIdAsync(id, ct));
        }

        [HttpPost(ActivitiesImage.Add)]
        [SwaggerOperation(Summary = "Add a new ActivitiesImage", Description = "Adds a new ActivitiesImage.")]
        [ProducesResponseType(typeof(GetActivitiesImageDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("ActivitiesImage data", Required = true)] AddActivitiesImageDto dto,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesImageService.AddAsync(dto, ct));
        }

        [HttpPut(ActivitiesImage.Update)]
        [SwaggerOperation(Summary = "Update ActivitiesImage", Description = "Updates an existing ActivitiesImage.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("ActivitiesImage ID to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated ActivitiesImage data", Required = true)] UpdateActivitiesImageDto dto,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesImageService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(ActivitiesImage.Delete)]
        [SwaggerOperation(Summary = "Delete ActivitiesImage", Description = "Deletes a specific ActivitiesImage by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("ActivitiesImage ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _ActivitiesImageService.DeleteAsync(id, ct));
        }
    }
}
