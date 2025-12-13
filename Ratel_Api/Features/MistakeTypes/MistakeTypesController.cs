using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.MistakeTypes.MistakeTypesDto;
using Ratel_Api.Shared;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Shared.Helpers.Routing;

namespace Ratel_Api.Features.MistakeTypes
{
    [SwaggerTag("MistakeTypes management endpoints")]
    public class MistakeTypesController : AppControllerBase
    {
        private readonly IMistakeTypeService _mistakeTypeService;

        public MistakeTypesController(IMistakeTypeService mistakeTypeService)
        {
            _mistakeTypeService = mistakeTypeService;
        }

        [HttpGet(MistakeType.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all MistakeTypes", Description = "Retrieves all MistakeTypes.")]
        [ProducesResponseType(typeof(IEnumerable<GetMistakeTypeDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync([FromQuery] int page = 1,
            [FromQuery] int pageSize = 10, CancellationToken ct = default)
        {
            var result = await _mistakeTypeService.GetAllAsync(page, pageSize, ct);
            return Response(result);
        }

        [HttpGet(MistakeType.GetById)]
        [SwaggerOperation(Summary = "Get MistakeType by ID", Description = "Retrieve a MistakeType by its ID.")]
        [ProducesResponseType(typeof(GetMistakeTypeDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("MistakeType ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _mistakeTypeService.GetByIdAsync(id, ct));
        }

        [HttpPost(MistakeType.Add)]
        [SwaggerOperation(Summary = "Add a new MistakeType", Description = "Adds a new MistakeType.")]
        [ProducesResponseType(typeof(GetMistakeTypeDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("MistakeType data", Required = true)] AddMistakeTypeDto dto,
            CancellationToken ct = default)
        {
            return Response(await _mistakeTypeService.AddAsync(dto, ct));
        }

        [HttpPut(MistakeType.Update)]
        [SwaggerOperation(Summary = "Update MistakeType", Description = "Updates an existing MistakeType.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("MistakeType ID to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated MistakeType data", Required = true)] UpdateMistakeTypeDto dto,
            CancellationToken ct = default)
        {
            return Response(await _mistakeTypeService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(MistakeType.Delete)]
        [SwaggerOperation(Summary = "Delete MistakeType", Description = "Deletes a specific MistakeType by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("MistakeType ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _mistakeTypeService.DeleteAsync(id, ct));
        }
    }
}
