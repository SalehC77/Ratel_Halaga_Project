using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.ExamResults;
using Ratel_Api.Features.Exams.ExamsDto.TeacherExamDto;
using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Swashbuckle.AspNetCore.Annotations;

[SwaggerTag("Teacher exam results (per student) endpoints")]
public class ExamResultsController : AppControllerBase
{
    private readonly IExamResultService _examResultService;

    public ExamResultsController(IExamResultService examResultService)
    {
        _examResultService = examResultService;
    }

    [HttpPost(Routing.ExamResults.SaveMemorization)]
    [SwaggerOperation(
        Summary = "Save memorization exam result",
        Description = "Teacher saves memorization exam result for a specific student.")]
    [ProducesResponseType(typeof(GetStudentExamDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IActionResult> SaveMemorizationAsync(
        [FromBody, SwaggerParameter("Memorization exam result data", Required = true)] SaveStudentMemorizationExamDto dto,
        CancellationToken ct = default)
    {
        return Response(await _examResultService.SaveMemorizationAsync(dto, ct));
    }

    [HttpPost(Routing.ExamResults.SaveManhaj)]
    [SwaggerOperation(
        Summary = "Save manhaj exam result",
        Description = "Teacher saves manhaj exam result for a specific student.")]
    [ProducesResponseType(typeof(GetStudentExamDto), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IActionResult> SaveManhajAsync(
        [FromBody, SwaggerParameter("Manhaj exam result data", Required = true)] SaveStudentManhajExamDto dto,
        CancellationToken ct = default)
    {
        return Response(await _examResultService.SaveManhajAsync(dto, ct));
    }

    [HttpGet(Routing.ExamResults.GetStudentExam)]
    [SwaggerOperation(
        Summary = "Get student exam result",
        Description = "Get the exam result for a specific exam and student.")]
    [ProducesResponseType(typeof(GetStudentExamDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> GetStudentExamAsync(
        [FromRoute] int examId,
        [FromRoute] int studentId,
        CancellationToken ct = default)
    {
        return Response(await _examResultService.GetStudentExamAsync(examId, studentId, ct));
    }
    [HttpGet(Routing.ExamResults.GetTeacherExams)]
    [SwaggerOperation(
           Summary = "Get exams for a teacher",
           Description = "Retrieves a paginated list of student exam results for all exams that belong to the teacher's Halaqas. Optionally filters to only active exams (within StartDateTime and EndDateTime).")]
    [ProducesResponseType(typeof(PagedResponse<GetStudentExamDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTeacherExamsAsync(
           [FromRoute, SwaggerParameter("Teacher ID (as stored on Halaqa.TeacherId)", Required = true)]
            int teacherUserId,
           [FromQuery, SwaggerParameter("Page number (starting from 1)")] int page = 1,
           [FromQuery, SwaggerParameter("Page size")] int pageSize = 10,
           [FromQuery, SwaggerParameter("If true, only exams whose time window is currently active will be returned")]
            bool onlyActive = true,
           CancellationToken ct = default)
    {
        var result = await _examResultService.GetTeacherExamsAsync(
            teacherUserId,
            page,
            pageSize,
            ct,
            onlyActive);

        return Response(result);
    }
}
