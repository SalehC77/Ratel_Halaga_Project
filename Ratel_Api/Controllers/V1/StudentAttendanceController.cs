
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Dto.StudentAttendanceDto;
using Ratel_Api.Entities;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Ratel_Api.Services;
using Swashbuckle.AspNetCore.Annotations;
using Ratel_Api.Helpers;
namespace Ratel_Api.Controllers.V1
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

        [HttpPost(Routing.StudentAttendanceRouting.Add)]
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



        [HttpPut(Routing.StudentAttendanceRouting.UpdateList)]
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


        [HttpGet( Routing.StudentAttendanceRouting.HalaqaStatistics)]
        [SwaggerOperation(Summary = "Get All Halaqa Attendance Statists Async", Description = "Retrieves daily attendance statistics for a specific halaqa, with optional filtering and pagination.")]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<AttendanceDailyCountsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetAllHalaqaAttendanceStatistsAsync(
        [FromQuery, SwaggerParameter("Halaqa ID to filter by", Required = true)] int halaqaId,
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



       

        [HttpGet(Routing.StudentAttendanceRouting.OverallStatistics)]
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

        [HttpGet(Routing.StudentAttendanceRouting.HalaqaStudentsPercentage)]
        [SwaggerOperation(Summary = "Get Students Attendance Percentage by Halaqa", Description = "Retrieves a list of students with their attendance percentage for a specific halaqa.")]
        [ProducesResponseType(typeof(ApiResponse<List<StudentAttendancePercentageDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetStudentsAttendancePercentageByHalaqahIdAsync(
        [SwaggerParameter("Halaqa ID", Required = true)] int halaqaId,
        CancellationToken ct)
        {
            var result = await _studentAttendanceService.GetStudentsAttendancePercentageAsync(halaqaId, ct);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

    
        [HttpGet(Routing.StudentAttendanceRouting.StudentPercentage)]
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



        [HttpGet(Routing.StudentAttendanceRouting.HalaqaAttendanceEdit)]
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

        [HttpGet(Routing.StudentAttendanceRouting.HalaqaAttendanceRecord)]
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

        [HttpGet(Routing.StudentAttendanceRouting.TopStudents)]
        [SwaggerOperation(
            Summary = "Get Top/Lowest Absent Students by Halaqa",
            Description = "Retrieves the top (most absent) or bottom (least absent/most present) students in a halaqa based on total absence count."
        )]
        [ProducesResponseType(typeof(ApiResponse<List<StudentAttendancePercentageDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [MapToApiVersion("1.0")]

        public async Task<IActionResult> GetTopOrLowestAbsentStudentsAsync(
            [FromRoute, SwaggerParameter("Halaqa ID", Required = true)] int halaqaId,
            [FromQuery, SwaggerParameter("Sorting method: 'highest' (default) for most absent, or 'lowest' for least absent.", Required = false)]
            string orderBy = "highest",
            [FromQuery, SwaggerParameter("Number of records to return (default is 5).", Required = false)]
            int take = 5,
            CancellationToken ct = default)
        {
            var result = await _studentAttendanceService.GetHalaqaAttendanceStatisticsHeigetOrLowest(halaqaId, orderBy, take, ct);
            return Ok(result);
        }

    }
}



