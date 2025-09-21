//using Microsoft.AspNetCore.Mvc;
//using Ratel_Api.Dto.Attendance;
//using Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;
//using Swashbuckle.AspNetCore.Annotations;

//namespace Ratel_Api.Controllers.V1
//{
//    [SwaggerTag("Manage Students and Teachers Attendance")]
//    public class AttendanceController : AppControllerBase
//    {
//        private readonly IAttendanceService _attendanceService;

//        public AttendanceController(IAttendanceService attendanceService)
//        {
//            _attendanceService = attendanceService;
//        }


//        [HttpPost(Routing.Attendance.AddStudentEval)]
//        [SwaggerOperation(Summary = "Add Student Daily Evaluation", Description = "Creates a new daily evaluation for a student.")]
//        [ProducesResponseType(typeof(GetStudentEvaluationDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> AddStudentEvaluationAsync(
//            [FromBody, SwaggerParameter("Student evaluation data to add", Required = true)] AddStudentEvaluationDto dto,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.AddStudentEvaluationAsync(dto, ct);
//            return Response(result);
//        }

//        [HttpPut(Routing.Attendance.UpdateStudentEval)]
//        [SwaggerOperation(Summary = "Update Student Daily Evaluation", Description = "Updates an existing daily evaluation of a student.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> UpdateStudentEvaluationAsync(
//            [FromRoute, SwaggerParameter("ID of the evaluation to update", Required = true)] int id,
//            [FromBody, SwaggerParameter("Updated student evaluation data", Required = true)] UpdateStudentEvaluationDto dto,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.UpdateStudentEvaluationAsync(id, dto, ct);
//            return Response(result);
//        }

//        [HttpGet(Routing.Attendance.GetStudentEval)]
//        [SwaggerOperation(Summary = "Get Student Evaluation by ID", Description = "Retrieves a specific student's daily evaluation by ID.")]
//        [ProducesResponseType(typeof(GetStudentEvaluationDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> GetStudentEvaluationAsync(
//            [FromRoute, SwaggerParameter("ID of the student evaluation", Required = true)] int id,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.GetStudentEvaluationAsync(id, ct);
//            return Response(result);
//        }

//        [HttpGet(Routing.Attendance.GetStudentsDaily)]
//        [SwaggerOperation(Summary = "Get Students Daily Evaluations", Description = "Retrieves all student evaluations for a given Halaqa and optional date.")]
//        [ProducesResponseType(typeof(IEnumerable<GetStudentEvaluationDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> GetStudentsDailyAsync(
//            [FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int halaqaId,
//            [FromRoute, SwaggerParameter("Optional date filter", Required = false)] DateTime? date,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.GetStudentsDailyAsync(halaqaId, date, ct);
//            return Response(result);
//        }


//        [HttpPost(Routing.Attendance.AddTeacherAttendance)]
//        [SwaggerOperation(Summary = "Add Teacher Attendance", Description = "Creates a new teacher attendance record.")]
//        [ProducesResponseType(typeof(GetTeacherAttendanceDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> AddTeacherAttendanceAsync(
//            [FromBody, SwaggerParameter("Teacher attendance data to add", Required = true)] AddTeacherAttendanceDto dto,
//            [FromQuery, SwaggerParameter("ID of the recorder (who added the attendance)", Required = true)] int recordedBy,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.AddTeacherAttendanceAsync(dto, recordedBy, ct);
//            return Response(result);
//        }

//        [HttpPut(Routing.Attendance.UpdateTeacherAttendance)]
//        [SwaggerOperation(Summary = "Update Teacher Attendance", Description = "Updates an existing teacher attendance record.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> UpdateTeacherAttendanceAsync(
//            [FromRoute, SwaggerParameter("ID of the teacher attendance to update", Required = true)] int id,
//            [FromBody, SwaggerParameter("Updated teacher attendance data", Required = true)] UpdateTeacherAttendanceDto dto,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.UpdateTeacherAttendanceAsync(id, dto, ct);
//            return Response(result);
//        }

//        [HttpGet(Routing.Attendance.GetTeacherDaily)]
//        [SwaggerOperation(Summary = "Get Teachers Attendance by Date", Description = "Retrieves teacher attendance records for a specific date (optional).")]
//        [ProducesResponseType(typeof(IEnumerable<GetTeacherAttendanceDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [MapToApiVersion("1.0")]

//        public async Task<IActionResult> GetTeacherDailyAsync(
//            [FromRoute, SwaggerParameter("Optional date filter", Required = false)] DateTime? date,
//            CancellationToken ct)
//        {
//            var result = await _attendanceService.GetTeacherDailyAsync(date, ct);
//            return Response(result);
//        }
//    }
//}
