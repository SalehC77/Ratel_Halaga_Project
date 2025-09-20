//using Microsoft.AspNetCore.Components.Routing;
//using Microsoft.AspNetCore.Mvc;
//using Ratel_Api.Dto.ManahjPath;
//using Ratel_Api.Helpers;
//using Ratel_Api.Interfaces;
//using Ratel_Api.Services;
//using Swashbuckle.AspNetCore.Annotations;

//namespace Ratel_Api.Controllers.V1
//{
//    [SwaggerTag("Manage Memorization Paths")]
//    public class MemorizationPathsController : AppControllerBase
//    {
//        private readonly IMemorizationPathService _service;

//        public MemorizationPathsController(MemorizationPathService service)
//        {
//            _service = service;
//        }

//        [HttpPost(Routing.MemorizationPaths.Add)]
//        [SwaggerOperation(Summary = "Add a new memorization path", Description = "Creates a new memorization path.")]
//        [ProducesResponseType(typeof(GetMemorizationPathDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
//        public async Task<IActionResult> AddAsync([FromBody, SwaggerParameter("Memorization path data to add", Required = true)] AddMemorizationPathDto dto)
//        {
//            var result = await _service.AddAsync(dto);
//            return Response(result);
//        }

//        [HttpGet(Routing.MemorizationPaths.GetAll)]
//        [SwaggerOperation(Summary = "Get all memorization paths", Description = "Retrieves all memorization paths.")]
//        [ProducesResponseType(typeof(IEnumerable<GetMemorizationPathDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetAllAsync()
//        {
//            var result = await _service.GetAllAsync();
//            return Response(result);
//        }

//        [HttpGet(Routing.MemorizationPaths.GetById)]
//        [SwaggerOperation(Summary = "Get memorization path by ID", Description = "Retrieves a specific memorization path by its ID.")]
//        [ProducesResponseType(typeof(GetMemorizationPathDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetByIdAsync([FromRoute, SwaggerParameter("ID of the memorization path", Required = true)] int id)
//        {
//            var result = await _service.GetByIdAsync(id);
//            return Response(result);
//        }

//        [HttpPut(Routing.MemorizationPaths.Update)]
//        [SwaggerOperation(Summary = "Update a memorization path", Description = "Updates an existing memorization path.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> UpdateAsync(
//            [FromRoute, SwaggerParameter("ID of the memorization path to update", Required = true)] int id,
//            [FromBody, SwaggerParameter("Updated memorization path data", Required = true)] UpdateMemorizationPathDto dto)
//        {
//            dto.PathId = id;
//            var result = await _service.UpdateAsync(dto);
//            return Response(result);
//        }

//        [HttpDelete(Routing.MemorizationPaths.Delete)]
//        [SwaggerOperation(Summary = "Delete a memorization path", Description = "Deletes a specific memorization path by its ID.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> DeleteAsync([FromRoute, SwaggerParameter("ID of the memorization path to delete", Required = true)] int id)
//        {
//            var result = await _service.DeleteAsync(id);
//            return Response(result);
//        }

//        [HttpGet(Routing.MemorizationPaths.Details)]
//        [SwaggerOperation(Summary = "Get memorization path details", Description = "Retrieves detailed information about a memorization path.")]
//        [ProducesResponseType(typeof(DetailsMemorizationPathDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> DetailsAsync([FromRoute, SwaggerParameter("ID of the memorization path", Required = true)] int id)
//        {
//            var result = await _service.DetailsAsync(id);
//            return Response(result);
//        }

//        [HttpGet(Routing.MemorizationPaths.Exists)]
//        [SwaggerOperation(Summary = "Check if memorization path exists", Description = "Checks if a memorization path exists by ID.")]
//        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
//        public async Task<IActionResult> ExistsAsync([FromRoute, SwaggerParameter("ID of the memorization path", Required = true)] int id)
//        {
//            var result = await _service.ExistsAsync(id);
//            return Response(result);
//        }
//    }
//}
