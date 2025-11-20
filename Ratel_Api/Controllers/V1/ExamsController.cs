using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Exams management endpoints")]
    public class ExamsController : AppControllerBase
    {
        private readonly IExamService _examService;

        public ExamsController(IExamService examService)
        {
            _examService = examService;
        }

        [HttpGet(Routing.Exams.GetAll)]
        [SwaggerOperation(
            Summary = "Retrieve exams",
            Description = "Retrieves exams with filters and pagination.")]
        [ProducesResponseType(typeof(IEnumerable<GetExamDto>), 200)]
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
            Description = "Retrieve a single exam by ID.")]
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
            Summary = "Add exam",
            Description = "Adds a new exam. For memorization exams, includes surah range and mistakes.")]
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
            Description = "Updates an existing exam.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("Exam ID", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated exam data", Required = true)] UpdateExamDto dto,
            CancellationToken ct = default)
        {
            dto.Id = id;
            return Response(await _examService.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(Routing.Exams.Delete)]
        [SwaggerOperation(
            Summary = "Delete exam",
            Description = "Deletes an exam by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("Exam ID", Required = true)] int id,
            CancellationToken ct = default)
        {
            return Response(await _examService.DeleteAsync(id, ct));
        }
    }
}
