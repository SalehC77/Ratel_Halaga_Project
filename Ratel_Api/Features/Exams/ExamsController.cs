using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.Exams.ExamsDto;
using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Swashbuckle.AspNetCore.Annotations;

[SwaggerTag("Exam definition management (by manager)")]
public class ExamsController : AppControllerBase
{
    private readonly IExamService _examService;

    public ExamsController(IExamService examService)
    {
        _examService = examService;
    }

    [HttpGet(Routing.Exams.GetAll)]
    [SwaggerOperation(
        Summary = "Retrieve all exams",
        Description = "Retrieves all exams with filtering and pagination.")]
    [ProducesResponseType(typeof(PagedResponse<GetExamDto>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> GetAllAsync(
        [FromQuery] ExamFilterDto filter,
        CancellationToken ct = default)
    {
        var result = await _examService.GetAllAsync(filter, ct);
        return Response(result);
    }

    [HttpGet(Routing.Exams.GetById)]
    [SwaggerOperation(
        Summary = "Get exam by ID",
        Description = "Retrieve a single exam definition by its ID.")]
    [ProducesResponseType(typeof(GetExamDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> GetByIdAsync(
        [FromRoute, SwaggerParameter("Exam ID", Required = true)] int id,
        CancellationToken ct = default)
    {
        return Response(await _examService.GetByIdAsync(id, ct));
    }

    [HttpPost(Routing.Exams.Add)]
    [SwaggerOperation(
        Summary = "Add a new exam",
        Description = "Adds a new exam definition for a specific Halaqa (memorization or manhaj).")]
    [ProducesResponseType(typeof(GetExamDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IActionResult> AddAsync(
        [FromBody, SwaggerParameter("Exam data", Required = true)] AddExamDto dto,
        CancellationToken ct = default)
    {
        return Response(await _examService.AddAsync(dto, ct));
    }

    [HttpPut(Routing.Exams.Update)]
    [SwaggerOperation(
        Summary = "Update exam",
        Description = "Updates an existing exam definition.")]
    [ProducesResponseType(typeof(string), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute, SwaggerParameter("Exam ID to update", Required = true)] int id,
        [FromBody, SwaggerParameter("Updated exam data", Required = true)] UpdateExamDto dto,
        CancellationToken ct = default)
    {
        var result = await _examService.UpdateAsync(id, dto, ct);
        return Response(result);
    }

    [HttpDelete(Routing.Exams.Delete)]
    [SwaggerOperation(
        Summary = "Delete exam",
        Description = "Deletes a specific exam by ID (and optionally all related student results).")]
    [ProducesResponseType(typeof(string), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> DeleteAsync(
        [FromRoute, SwaggerParameter("Exam ID", Required = true)] int id,
        CancellationToken ct = default)
    {
        return Response(await _examService.DeleteAsync(id, ct));
    }
}
