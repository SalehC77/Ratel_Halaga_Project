//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Ratel_Api.Dto.Users;
//using Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;
//using Swashbuckle.AspNetCore.Annotations;

//namespace Ratel_Api.Controllers.V1
//{
//    [Authorize(Roles = "أداري")]
//    [SwaggerTag("Manage Users")]
//    public class UsersController : AppControllerBase
//    {
//        private readonly IUserService _userService;

//        public UsersController(IUserService userService)
//        {
//            _userService = userService;
//        }
//        [HttpGet(Routing.Users.GetAll)]
//        [SwaggerOperation(Summary = "Get all users", Description = "Retrieves a list of all users with their roles.")]
//        [ProducesResponseType(typeof(IEnumerable<GetUserDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        [AllowAnonymous]
//        public async Task<IActionResult> GetAllAsync()
//        {
//            var result = await _userService.GetAllAsync();
//            return Response(result);
//        }

//        [HttpGet(Routing.Users.GetById)]
//        [SwaggerOperation(Summary = "Get user by ID", Description = "Retrieves details of a specific user.")]
//        [ProducesResponseType(typeof(GetUserDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetByIdAsync(
//            [FromRoute, SwaggerParameter("ID of the user (string GUID)", Required = true)] string id)
//        {
//            var result = await _userService.GetByIdAsync(id);
//            return Response(result);
//        }
//        //[HttpGet(Routing.Users.Details)]
//        //public async Task<IActionResult> DetailsAsync([FromRoute, SwaggerParameter("ID of the user to Details (string GUID)", Required = true)] string id)
//        //{
//        //    var result = await _userService.DetailsAsync(id);
//        //    return Response(result);
//        //}


//        [HttpPost(Routing.Users.Add)]
//        [SwaggerOperation(Summary = "Create user", Description = "Creates a new user and assigns a role.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> AddAsync(
//            [FromBody, SwaggerParameter("User data to add", Required = true)] AddUserDto dto)
//        {
//            var result = await _userService.AddAsync(dto);
//            return Response(result);
//        }


//        [HttpPut(Routing.Users.Update)]
//        [SwaggerOperation(Summary = "Update user", Description = "Updates an existing user's details and role.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> UpdateAsync(
//            [FromRoute, SwaggerParameter("ID of the user to update (string GUID)", Required = true)] string id,
//            [FromBody, SwaggerParameter("Updated user data", Required = true)] UpdateUserDto dto)
//        {
//            var result = await _userService.UpdateAsync(id, dto);
//            return Response(result);
//        }

//        [HttpDelete(Routing.Users.Delete)]
//        [SwaggerOperation(Summary = "Delete user", Description = "Deletes a user by ID.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> DeleteAsync(
//            [FromRoute, SwaggerParameter("ID of the user to Delete (string GUID)", Required = true)] string id)
//        {
//            var result = await _userService.DeleteAsync(id);
//            return Response(result);
//        }

//    }
//}
