using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.Attendance;
using Ratel_Api.Dto.TeacherAttendance;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Controllers.V1
{
    //[Route("api/[controller]")]
    [ApiController]
    [SwaggerTag("Teacher Attendance management endpoints")]
    public class TeacherAttendanceController : ControllerBase
    {
        private readonly ITeacherAttendanceService _teacherAttendanceService;

        public TeacherAttendanceController(ITeacherAttendanceService teacherAttendanceService)
        {
            _teacherAttendanceService = teacherAttendanceService;
        }

        [HttpPost(Routing.TeacherAttendances.Add)]
        [SwaggerOperation(Summary = "Add teacher attendance", Description = "Adds a new teacher attendance record.")]
        [ProducesResponseType(typeof(GetTeacherAttendanceDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddTeacherAttendanceDto ([FromBody] AddTeacherAttendanceDto dto, CancellationToken ct = default)
        {
            int recordedBy = 1; 
            var result = await _teacherAttendanceService.AddTeacherAttendanceAsync(dto, recordedBy, ct);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPut( Routing.TeacherAttendances.Update)]
        [SwaggerOperation(Summary = "Update teacher attendance", Description = "Updates an existing teacher attendance record.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateTeacherAttendanceDto(int id, [FromBody] UpdateTeacherAttendanceDto dto, CancellationToken ct = default)
        {
            var result = await _teacherAttendanceService.UpdateTeacherAttendanceAsync(id, dto, ct);
            return StatusCode((int)result.StatusCode, result);
        }



        [HttpGet(Routing.TeacherAttendances.GetDaily)]
        [SwaggerOperation(Summary = "Get daily teacher attendance", Description = "Retrieve teacher attendance records for a specific day.")]
        [ProducesResponseType(typeof(IEnumerable<GetTeacherAttendanceDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetDailyAsync([FromQuery] DateOnly? date, CancellationToken ct = default)
        {
            var result = await _teacherAttendanceService.GetTeacherAttendanceDailyAsync(date, ct);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpGet(Routing.TeacherAttendances.GetPercentage)]
        [SwaggerOperation(Summary = "Get teacher attendance percentage", Description = "Calculate attendance percentage for a specific teacher.")]
        [ProducesResponseType(typeof(decimal), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetPercentageAsync(int teacherId, CancellationToken ct = default)
        {
            var result = await _teacherAttendanceService.GetTeacherAttendancePercentageAsync(teacherId, ct);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpGet(Routing.TeacherAttendances.GetStatistics)]
        [SwaggerOperation(Summary = "Get overall teachers attendance statistics", Description = "Retrieve attendance statistics for all teachers.")]
        [ProducesResponseType(typeof(List<AllTeachersAttendanceStatistcs>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetStatisticsAsync(CancellationToken ct = default)
        {
            var result = await _teacherAttendanceService.GetOverallTeachersAttendanceStatisticsAsync(ct);
            return StatusCode((int)result.StatusCode, result);
        }




        [HttpGet(Routing.TeacherAttendances.GetLogs)]
        [SwaggerOperation(Summary = "Get paginated teacher attendance records", Description = "Retrieve paginated attendance records for a specific teacher.")]
        [ProducesResponseType(typeof(PagedResponse<TeacharAttendanceStatistsDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetTeacherAttendanceStatistsPaginatedAsync(int teacherId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
        {
            var result = await _teacherAttendanceService.AllTeacherAttendanceStatists(teacherId, page, pageSize, ct);
            return StatusCode((int)result.StatusCode, result);
        }

    }
}
