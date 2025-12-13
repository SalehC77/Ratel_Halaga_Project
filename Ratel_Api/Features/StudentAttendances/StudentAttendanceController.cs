using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Ratel_Api.Shared.ApiResponse;
using Ratel_Api.Features.StudentAttendance.StudentAttendanceDto;
namespace Ratel_Api.Features.StudentAttendances
{

    [SwaggerTag("Manage Students  Attendance")]
    [ApiController]
    public class StudentAttendanceController : AppControllerBase
    {
        private readonly IStudentAttendanceService _studentAttendanceService;

        public StudentAttendanceController(IStudentAttendanceService studentAttendanceService)
        {
            _studentAttendanceService = studentAttendanceService;
        }

        [HttpPost(Routing.StudentAttendances.Add)]
        [SwaggerOperation(Summary = "Add Student Attendance", Description = "Creates new attendance records for a list of students for the current day.")]
        [ProducesResponseType(typeof(List<AddStudentAttendanceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> AddStudentAttendanceAsync(
        [FromBody, SwaggerParameter("List of student attendance data to add", Required = true)] List<AddStudentAttendanceDto> dtoList,
        CancellationToken ct)
        {
            var result = await _studentAttendanceService.AddStudentAttendanceAsync(dtoList, ct);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);

        }



        [HttpPut(Routing.StudentAttendances.UpdateList)]
        [SwaggerOperation(Summary = "Update Full Attendance List",
        Description = "Updates the entire attendance list sent in the body. The list must contain the StudentAttendanceId, HalaqaId, and Date for context.")]
        [ProducesResponseType(typeof(ApiResponse<List<GetStudentAttendanceDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> UpdateStudentAttendanceAsync(
        [FromBody, SwaggerParameter("List of the entire attendance record (GetStudentAttendanceDto) to update", Required = true)]
         List<GetStudentAttendanceDto> dtoList, CancellationToken ct)
        {
            var result = await _studentAttendanceService.UpdateStudentAttendanceAsync(dtoList, ct);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return Response(result);
        }


        [HttpGet( Routing.StudentAttendances.HalaqaStatistics)]
        [SwaggerOperation(Summary = "Get All Halaqa Attendance Statists Async", Description = "Retrieves daily attendance statistics for a specific halaqa, with optional filtering and pagination.")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<AttendanceDailyCountsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetAllHalaqaAttendanceStatistsAsync(
        [FromRoute, SwaggerParameter("Halaqa ID to filter by", Required = true)] int halaqaId,
        [FromQuery] DailyStatisticsFilterDto filters,
        CancellationToken ct)
        {
            var result = await _studentAttendanceService.AllHalaqaAttendanceStatists(halaqaId, filters, ct);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }



       

        [HttpGet(Routing.StudentAttendances.OverallStatistics)]
        [SwaggerOperation(Summary = "Get Overall Attendance Statistics", Description = "Retrieves overall attendance rate for all halaqas.")]
        [ProducesResponseType(typeof(List<HalaqaOverallStatisticsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetHalaqaOverallStatisticsAsync(CancellationToken ct)
        {
            var result = await _studentAttendanceService.GetOverallHalaqasAttendanceStatisticsAsync(ct);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [HttpGet(Routing.StudentAttendances.HalaqaStudentsPercentage)]
        [SwaggerOperation(Summary = "Get Students Attendance Percentage by Halaqa", Description = "Retrieves a list of students with their attendance percentage for a specific halaqa.")]
        [ProducesResponseType(typeof(ApiResponse<List<StudentAttendancePercentageDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetStudentsAttendancePercentageByHalaqahIdAsync(
        [SwaggerParameter("Halaqa ID", Required = true)] int halaqaId,string orderBy,
        CancellationToken ct)
        {
            var result = await _studentAttendanceService.GetStudentsAttendancePercentageAsync(halaqaId,orderBy, ct);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

    
        [HttpGet(Routing.StudentAttendances.StudentPercentage)]
        [SwaggerOperation(Summary = "Get Student Attendance Percentage", Description = "Retrieves the attendance percentage for a specific student.")]
        [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetStudentAttendancePercentageAsync(
        [SwaggerParameter("Student ID", Required = true)] int studentId,
         CancellationToken ct)
        {
            var result = await _studentAttendanceService.GetStudentAttendancePercentageByStudentIdAsync(studentId, ct);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }



        [HttpGet(Routing.StudentAttendances.HalaqaAttendanceEdit)]
        [SwaggerOperation(Summary = "Get Existing Attendance Record for Editing or showing",
         Description = "Retrieves the pre-recorded attendance list for a halaqa on a specific date (or today). Returns 404 if no record exists.")]
        [ProducesResponseType(typeof(ApiResponse<List<GetStudentAttendanceDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetExistingAttendanceRecord(
         [FromRoute, SwaggerParameter("Halaqa ID", Required = true)] int halaqaId,
         [FromQuery, SwaggerParameter("Optional: Date of the record (e.g., 2025-09-28). If null, uses today.", Required = false)] DateTime? date,
         CancellationToken ct)
        {
            var result = await _studentAttendanceService.GetExistingAttendanceForShowOrEditAsync(halaqaId, date, ct);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return NotFound(result);
        }

        [HttpGet(Routing.StudentAttendances.HalaqaAttendanceRecord)]
        [SwaggerOperation(
            Summary = "Get Halaqa Attendance Records by Period",
            Description = "Retrieves all recorded attendance logs for a specific Halaqa, filtered by a time period (week, month, 2months, etc.)."
        )]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<GetStudentAttendanceDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetHalaqaAttendanceByPeriodAsync(
            [FromRoute, SwaggerParameter("Halaqa ID", Required = true)] int halaqaId,
            [FromQuery, SwaggerParameter("Period filter: e.g., 'week', 'month', '2months'. Default is 'week'.", Required = false)]
            string period = "week", // default أسبوع
            CancellationToken ct = default)
        {
            var result = await _studentAttendanceService.GetHalaqaAttendanceByPeroidAsync(halaqaId, period, ct);

            return StatusCode((int)result.StatusCode, result);
        }



    }
}



