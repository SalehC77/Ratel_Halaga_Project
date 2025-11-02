using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.Exams;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Manage Exams")]
    public class ExamController : AppControllerBase
    {
        private readonly IExamService _examService;

        public ExamController(IExamService examService)
        {
            _examService = examService;
        }

        [HttpPost(Routing.Exams.Add)]
        [SwaggerOperation(Summary = "Add a new Exam", Description = "Creates a new Exam record.")]
        [ProducesResponseType(typeof(ReturnExamDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAsync(
                    [FromBody, SwaggerParameter("Exam data to add", Required = true)] AddExamDto examDto)
        {
            var result = await _examService.AddExamAsync(examDto);
            return Response(result);
        }

        [HttpGet(Routing.Exams.GetAll)]
        [SwaggerOperation(Summary = "Get all Exams", Description = "Retrieves all Exams in the system.")]
        [ProducesResponseType(typeof(IEnumerable<ReturnExamDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _examService.GetAllAsync();
            return Response(result);
        }

        [HttpGet(Routing.Exams.GetById)]
        [SwaggerOperation(Summary = "Get Exam by ID", Description = "Retrieves a specific Exam by their ID.")]
        [ProducesResponseType(typeof(ReturnExamDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("ID of the Exam", Required = true)] int id)
        {
            var result = await _examService.GetByIdAsync(id);
            return Response(result);
        }

        [HttpPut(Routing.Exams.Update)]
        [SwaggerOperation(Summary = "Update a Exam", Description = "Updates an existing Exam record.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("ID of the Exam to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated Exam data", Required = true)] UpdateExamDto examDto)
        {
            var result = await _examService.UpdateAsync(id, examDto);
            return Response(result);
        }

        [HttpDelete(Routing.Exams.Delete)]
        [SwaggerOperation(Summary = "Delete a Exam", Description = "Deletes a specific Exam by their ID.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("ID of the Exam to delete", Required = true)] int id)
        {
            var result = await _examService.DeleteAsync(id);
            return Response(result);
        }

        [HttpPost("api/mobile/teachers/exams")]
        [SwaggerOperation(Summary = "Create exam (mobile teacher). Allowed only on scheduled/allowed date.")]
        [ProducesResponseType(typeof(ReturnExamDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddExamByTeacherMobileAsync([FromBody] AddExamDto dto,string userId, CancellationToken ct = default)
        {
            //// get user id from JWT
            //string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
            //if (string.IsNullOrWhiteSpace(userId))
            //{
            //    return BadRequest(new { message = "المستخدم غير مصرح" });
            //}
            var result = await _examService.AddExamByTeacherMobileAsync(dto, userId, ct);
            return Response(result);

        }


        //[HttpGet(Routing.Exams.Prepare)]
        //[SwaggerOperation(
        //    Summary = "Prepare exam entry rows",
        //    Description = "Loads students for a specific Halaqa so exams can be entered."
        //)]
        //[ProducesResponseType(typeof(IEnumerable<ExamEntryRowDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        //public async Task<IActionResult> PrepareAsync(
        //    [FromQuery, SwaggerParameter("Halaqa ID to prepare exam for", Required = true)] int halaqaId,
        //    [FromQuery, SwaggerParameter("Exam date (optional)", Required = false)] DateTime? selectedDate,
        //    [FromQuery, SwaggerParameter("Exam type: شهري or نهائي", Required = true)] string examType)
        //{
        //    var result = await _examService.PrepareExamEntriesAsync(halaqaId, selectedDate, examType);
        //    return Response(result);
        //}

        //[HttpPost(Routing.Exams.Save)]
        //[SwaggerOperation(
        //    Summary = "Save exam results",
        //    Description = "Saves exam results for all students in a Halaqa."
        //)]
        //[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        //public async Task<IActionResult> SaveAsync(
        //    [FromBody, SwaggerParameter("Exam results data to save", Required = true)] SaveExamDto dto)
        //{
        //    var result = await _examService.SaveExamAsync(dto);
        //    return Response(result);
        //}
    }
}
