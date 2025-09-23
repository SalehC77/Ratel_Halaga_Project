using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Ratel_Api.Services;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Manage Halaqat")]
    public class HalaqaController : AppControllerBase
    {
        private readonly IHalaqaService _halaqaService;

        public HalaqaController(IHalaqaService halaqaService)
        {
            _halaqaService = halaqaService;
        }

        [HttpPost(Routing.Halaqas.Add)]
        [SwaggerOperation(Summary = "Add a new Halaqa", Description = "Creates a new Halaqa with optional Manhajs and Paths.")]
        [ProducesResponseType(typeof(ReturnHalaqaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddAsync([FromBody, SwaggerParameter("Halaqa data to add", Required = true)] AddHalaqaDto dto)
        {
            var result = await _halaqaService.AddAsync(dto);
            return Response(result);
        }

        [HttpGet(Routing.Halaqas.GetAll)]
        [SwaggerOperation(Summary = "Get all Halaqat", Description = "Retrieves all Halaqat in the system with optional filters and pagination.")]
        [ProducesResponseType(typeof(PaginatedResult<GetHalaqaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] string? name,
            [FromQuery] int? academicYearId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var result = await _halaqaService.GetAllAsync(name, academicYearId, page, pageSize, ct);
            return Response(result);
        }


        [HttpGet(Routing.Halaqas.GetById)]
        [SwaggerOperation(Summary = "Get Halaqa by ID", Description = "Retrieves a specific Halaqa by its ID.")]
        [ProducesResponseType(typeof(GetHalaqaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByIdAsync([FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id)
        {
            var result = await _halaqaService.GetByIdAsync(id);
            return Response(result);
        }

        [HttpPut(Routing.Halaqas.Update)]
        [SwaggerOperation(Summary = "Update a Halaqa", Description = "Updates an existing Halaqa, including Manhajs and Paths.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("ID of the Halaqa to update", Required = true)] int id,
            [FromBody, SwaggerParameter("Updated Halaqa data", Required = true)] UpdateHalaqaDto dto)
        {
            var result = await _halaqaService.UpdateAsync(id, dto);
            return Response(result);
        }

        [HttpDelete(Routing.Halaqas.Delete)]
        [SwaggerOperation(Summary = "Delete a Halaqa", Description = "Deletes a specific Halaqa by its ID.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAsync([FromRoute, SwaggerParameter("ID of the Halaqa to delete", Required = true)] int id)
        {
            var result = await _halaqaService.DeleteAsync(id);
            return Response(result);
        }
        [HttpGet(Routing.Halaqas.Details)]
        [SwaggerOperation(Summary = "Get Halaqa details by ID", Description = "Retrieves full details of a Halaqa including Manhajs, Paths, Students, Teacher, and Academic Year.")]
        [ProducesResponseType(typeof(DetailsHalaqaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DetailsAsync([FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id)
        {
            var result = await _halaqaService.DetailsAsync(id);
            return Response(result);
        }
        [HttpPut(Halaqas.ChangeManhaj)]
        [SwaggerOperation(Summary = "Change the Manhaj of a Halaqa", Description = "Assigns a new Manhaj to a specific Halaqa.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeManhajAsync(
    [FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id,
    [FromBody, SwaggerParameter("New Manhaj ID to assign", Required = true)] int manhajId)
        {
            var result = await _halaqaService.ChangeManhajAsync(id, manhajId);
            return Response(result);
        }

        [HttpPut(Halaqas.AssignTeacher)]
        [SwaggerOperation(Summary = "Assign or change the Teacher of a Halaqa", Description = "Assigns or replaces the teacher for a specific Halaqa.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignTeacherAsync(
            [FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id,
            [FromBody, SwaggerParameter("Teacher ID to assign", Required = true)] int teacherId)
        {
            var result = await _halaqaService.AssignTeacherAsync(id, teacherId);
            return Response(result);
        }

        [HttpDelete(Halaqas.RemoveTeacher)]
        [SwaggerOperation(Summary = "Remove the Teacher from a Halaqa", Description = "Unassigns the teacher from a specific Halaqa.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveTeacherAsync(
            [FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id)
        {
            var result = await _halaqaService.RemoveTeacherAsync(id);
            return Response(result);
        }

        [HttpPost(Halaqas.AssignStudents)]
        [SwaggerOperation(Summary = "Assign students to a Halaqa", Description = "Assigns one or more students to a specific Halaqa.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignStudentsAsync(
            [FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id,
            [FromBody, SwaggerParameter("List of Student IDs to assign", Required = true)] List<int> studentIds)
        {
            var result = await _halaqaService.AssignStudentsAsync(id, studentIds);
            return Response(result);
        }

        [HttpDelete(Halaqas.RemoveStudent)]
        [SwaggerOperation(Summary = "Remove a student from a Halaqa", Description = "Removes a student from a specific Halaqa.")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveStudentAsync(
            [FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id,
            [FromRoute, SwaggerParameter("ID of the student to remove", Required = true)] int studentId)
        {
            var result = await _halaqaService.RemoveStudentAsync(id, studentId);
            return Response(result);
        }

    }
}
