//using Microsoft.AspNetCore.Mvc;
//using Ratel_Api.Dto.Roles;
//using Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;
//using Swashbuckle.AspNetCore.Annotations;

//namespace Ratel_Api.Controllers.V1
//{
//    [SwaggerTag("Manage Roles")]
//    public class RolesController : AppControllerBase
//    {
//        private readonly IRoleService _roleService;

//        public RolesController(IRoleService roleService)
//        {
//            _roleService = roleService;
//        }

//        [HttpPost(Routing.Roles.Add)]
//        [SwaggerOperation(Summary = "Add a new role", Description = "Creates a new role.")]
//        [ProducesResponseType(typeof(GetRoleDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> AddAsync(
//            [FromBody, SwaggerParameter("Role data to add", Required = true)] AddRoleDto dto,
//            CancellationToken cancellationToken)
//        {
//            var result = await _roleService.AddAsync(dto, cancellationToken);
//            return Response(result);
//        }

//        [HttpGet(Routing.Roles.GetAll)]
//        [SwaggerOperation(Summary = "Get all roles", Description = "Retrieves all roles.")]
//        [ProducesResponseType(typeof(IEnumerable<GetRoleDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
//        {
//            var result = await _roleService.GetAllAsync(cancellationToken);
//            return Response(result);
//        }

//        [HttpGet(Routing.Roles.GetById)]
//        [SwaggerOperation(Summary = "Get role by ID", Description = "Retrieves a specific role by its ID.")]
//        [ProducesResponseType(typeof(GetRoleDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetByIdAsync(
//            [FromRoute, SwaggerParameter("ID of the role", Required = true)] string id,
//            CancellationToken cancellationToken)
//        {
//            var result = await _roleService.GetByIdAsync(id, cancellationToken);
//            return Response(result);
//        }

//        [HttpPut(Routing.Roles.Update)]
//        [SwaggerOperation(Summary = "Update a role", Description = "Updates an existing role.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> UpdateAsync(
//            [FromBody, SwaggerParameter("Updated role data", Required = true)] UpdateRoleDto dto,
//            CancellationToken cancellationToken)
//        {
//            var result = await _roleService.UpdateAsync(dto, cancellationToken);
//            return Response(result);
//        }

//        [HttpDelete(Routing.Roles.Delete)]
//        [SwaggerOperation(Summary = "Delete a role", Description = "Deletes a specific role by its ID.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> DeleteAsync(
//            [FromRoute, SwaggerParameter("ID of the role to delete", Required = true)] string id,
//            CancellationToken cancellationToken)
//        {
//            var result = await _roleService.DeleteAsync(id, cancellationToken);
//            return Response(result);
//        }
//    }

//}
