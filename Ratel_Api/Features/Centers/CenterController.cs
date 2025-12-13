using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.Auth.AuthDto;
using Ratel_Api.Features.Centers.CenterDto;
using Ratel_Api.Services;
using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Features.Centers
{
    [SwaggerTag("Endpoints for managing Centers")]
    public class CenterController : AppControllerBase
    {
        private readonly ICenterService _centerService;

        public CenterController(ICenterService centerService)
        {
            _centerService = centerService;
        }

        [HttpPost(Routing.Center.Add)]
        [SwaggerOperation(Summary = "إضافة مركز جديد")]

        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [MapToApiVersion("1.0")]

        public async Task<IActionResult> Add([FromBody] AddCenterDto dto)
        {
            return Response(await _centerService.AddAsync(dto));
        }
    }
}

