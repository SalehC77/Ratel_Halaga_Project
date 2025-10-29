using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.Student;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Manage Students")]
    public class StudentController : AppControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost(Routing.Students.Add)]
        [SwaggerOperation(Summary = "Add a new student", Description = "Creates a new student record.")]
        [ProducesResponseType(typeof(ReturnStudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddAsync(
            [FromBody, SwaggerParameter("Student data to add", Required = true)] AddStudentDto studentDto)
        {
            var result = await _studentService.AddAsync(studentDto);
            return Response(result);
        }

        [HttpGet(Routing.Students.GetAll)]
        [SwaggerOperation(Summary = "Get all students", Description = "Retrieves all students in the system.")]
        [ProducesResponseType(typeof(IEnumerable<GetStudentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _studentService.GetAllAsync();
            return Response(result);
        }

        [HttpGet(Routing.Students.GetById)]
        [SwaggerOperation(Summary = "Get student by ID", Description = "Retrieves a specific student by their ID.")]
        [ProducesResponseType(typeof(GetStudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync(
            [FromRoute, SwaggerParameter("ID of the student", Required = true)] int id)
        {
            var result = await _studentService.GetByIdAsync(id);
            return Response(result);
        }
        [HttpGet(Routing.Students.Details)]
        [SwaggerOperation(Summary = "Get detailed student info", Description = "Retrieves full details about a specific student.")]
        [ProducesResponseType(typeof(StudentDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDetailsAsync(
        [FromRoute, SwaggerParameter("ID of the student", Required = true)] int id)
        {
            var result = await _studentService.GetDetailsAsync(id);
            return Response(result);
        }
        [HttpPut(Routing.Students.Update)]
        [SwaggerOperation(Summary = "Update a student", Description = "Updates an existing student record.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("ID of the student to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated student data", Required = true)] UpdateStudentDto studentDto)
        {
            var result = await _studentService.UpdateAsync(id, studentDto);
            return Response(result);
        }

        [HttpDelete(Routing.Students.Delete)]
        [SwaggerOperation(Summary = "Delete a student", Description = "Deletes a specific student by their ID.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync(
            [FromRoute, SwaggerParameter("ID of the student to delete", Required = true)] int id)
        {
            var result = await _studentService.DeleteAsync(id);
            return Response(result);
        }

        [HttpPut(Routing.Students.ChangeHalaqa)]
        [SwaggerOperation(Summary = "ChangeHalaqa", Description = " Change a specific student from halaga to another by their ID.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeHalaqa(
            [FromRoute, SwaggerParameter("ID of the student to Serach and Id of halaga to add at it", Required = true)] int id,int halagaId)
        {
            var result = await _studentService.ChangeHalaqa(id,halagaId);
            return Response(result);
        }



        [HttpGet(Routing.Students.GetHalaqa)]
        [SwaggerOperation(Summary = "Get halaga by studentID", Description = "Retrieves a specific halaga  by their studentID.")]
        [ProducesResponseType(typeof(GetStudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetHalaqa(
            [FromRoute, SwaggerParameter("ID of the student", Required = true)] int id)
        {
            var result = await _studentService.GetHalaqa(id);
            return Response(result);
        }



    }



}
