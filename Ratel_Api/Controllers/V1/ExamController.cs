//using Microsoft.AspNetCore.Mvc;
//using Ratel_Api.Dto.Exams;
//using Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;
//using Swashbuckle.AspNetCore.Annotations;

//namespace Ratel_Api.Controllers.V1
//{
//    [SwaggerTag("Manage Exams")]
//    public class ExamController : AppControllerBase
//    {
//        private readonly IExamService _examService;

//        public ExamController(IExamService examService)
//        {
//            _examService = examService;
//        }

//        [HttpGet(Routing.Exams.Prepare)]
//        [SwaggerOperation(
//            Summary = "Prepare exam entry rows",
//            Description = "Loads students for a specific Halaqa so exams can be entered."
//        )]
//        [ProducesResponseType(typeof(IEnumerable<ExamEntryRowDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> PrepareAsync(
//            [FromQuery, SwaggerParameter("Halaqa ID to prepare exam for", Required = true)] int halaqaId,
//            [FromQuery, SwaggerParameter("Exam date (optional)", Required = false)] DateTime? selectedDate,
//            [FromQuery, SwaggerParameter("Exam type: شهري or نهائي", Required = true)] string examType)
//        {
//            var result = await _examService.PrepareExamEntriesAsync(halaqaId, selectedDate, examType);
//            return Response(result);
//        }

//        [HttpPost(Routing.Exams.Save)]
//        [SwaggerOperation(
//            Summary = "Save exam results",
//            Description = "Saves exam results for all students in a Halaqa."
//        )]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> SaveAsync(
//            [FromBody, SwaggerParameter("Exam results data to save", Required = true)] SaveExamDto dto)
//        {
//            var result = await _examService.SaveExamAsync(dto);
//            return Response(result);
//        }
//    }
//}
