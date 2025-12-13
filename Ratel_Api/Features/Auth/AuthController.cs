using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.Auth.AuthDto;
using Ratel_Api.Features.Users.Users;
using Ratel_Api.Services;
using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Features.Auth
{
    [AllowAnonymous]

    [SwaggerTag("Authentication endpoints for login, password reset, and email confirmation")]

    public class AuthController : AppControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost(Routing.Auth.Login)]
        [SwaggerOperation(Summary = "User login", Description = "Authenticates a user and returns a JWT token.")]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [MapToApiVersion("1.0")]

        public async Task<IActionResult> Login([FromBody, SwaggerParameter("User login credentials", Required = true)] LoginDto loginDto)
        {
            return Response(await _authService.LoginAsync(loginDto));
        }
        [HttpGet(Routing.Auth.Me)]
        [SwaggerOperation(
         Summary = "Get current user info",
         Description = "Reads the token, and returns id, name, email, and selected role of the current user.")]
        [ProducesResponseType(typeof(CurrentUserDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 401)]
        public async Task<IActionResult> MeAsync(CancellationToken ct = default)
        {
            var result = await _authService.GetCurrentUserAsync(User, ct);
            return Response(result);
        }




    }
}
