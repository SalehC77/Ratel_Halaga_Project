using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.ExamType;
using Ratel_Api.Dto.MistakeType;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("ExamTypes management endpoints")]
    public class ExamTypesController : AppControllerBase
    {
        private readonly IExamTypeService _ExamTypeService;

        public ExamTypesController(IExamTypeService examTypeService)
        {
            _ExamTypeService = examTypeService;
        }

        [HttpGet(ExamsTypes.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all ExamTypes", Description = "Retrieves all ExamTypes.")]
        [ProducesResponseType(typeof(IEnumerable<GetExamTypeDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
        {
            var result = await _ExamTypeService.GetAllAsync(page, pageSize, ct);
            return Response(result);
        }

        [HttpGet(ExamsTypes.GetById)]
        [SwaggerOperation(Summary = "Get ExamsType by ID", Description = "Retrieve a ExamsType by its ID.")]
        [ProducesResponseType(typeof(GetExamTypeDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("ExamsType ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _ExamTypeService.GetByIdAsync(id, ct));
        }

        [HttpPost(ExamsTypes.Add)]
        [SwaggerOperation(Summary = "Add a new ExamsType", Description = "Adds a new ExamsType.")]
        [ProducesResponseType(typeof(GetExamTypeDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("MistakeType data", Required = true)] AddExamTypeDto dto,
            CancellationToken ct = default)
        {
            return Response(await _ExamTypeService.AddAsync(dto, ct));
        }

        [HttpPut(ExamsTypes.Update)]
        [SwaggerOperation(Summary = "Update ExamsType", Description = "Updates an existing ExamsType.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("ExamsType ID to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated ExamsType data", Required = true)] UpdateExamTypeDto dto,
            CancellationToken ct = default)
        {
            return Response(await _ExamTypeService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(ExamsTypes.Delete)]
        [SwaggerOperation(Summary = "Delete ExamsType", Description = "Deletes a specific ExamsType by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("ExamsType ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _ExamTypeService.DeleteAsync(id, ct));
        }
    }
}
