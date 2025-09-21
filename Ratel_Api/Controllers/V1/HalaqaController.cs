//using Microsoft.AspNetCore.Components.Routing;
//using Microsoft.AspNetCore.Mvc;
//using Ratel_Api.Dto.Halaga;
//using Ratel_Api.Helpers;
//using Ratel_Api.Services;
//using Swashbuckle.AspNetCore.Annotations;

//namespace Ratel_Api.Controllers.V1
//{
//    [SwaggerTag("Manage Halaqat")]
//    public class HalaqaController : AppControllerBase
//    {
//        private readonly HalaqaService _halaqaService;

//        public HalaqaController(HalaqaService halaqaService)
//        {
//            _halaqaService = halaqaService;
//        }

//        [HttpPost(Routing.Halaqas.Add)]
//        [SwaggerOperation(Summary = "Add a new Halaqa", Description = "Creates a new Halaqa with optional Manhajs and Paths.")]
//        [ProducesResponseType(typeof(ReturnHalaqaDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> AddAsync([FromBody, SwaggerParameter("Halaqa data to add", Required = true)] AddHalaqaDto dto)
//        {
//            var result = await _halaqaService.AddAsync(dto);
//            return Response(result);
//        }

//        [HttpGet(Routing.Halaqas.GetAll)]
//        [SwaggerOperation(Summary = "Get all Halaqat", Description = "Retrieves all Halaqat in the system.")]
//        [ProducesResponseType(typeof(IEnumerable<GetHalaqaDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetAllAsync()
//        {
//            var result = await _halaqaService.GetAllAsync();
//            return Response(result);
//        }

//        [HttpGet(Routing.Halaqas.GetById)]
//        [SwaggerOperation(Summary = "Get Halaqa by ID", Description = "Retrieves a specific Halaqa by its ID.")]
//        [ProducesResponseType(typeof(GetHalaqaDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> GetByIdAsync([FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id)
//        {
//            var result = await _halaqaService.GetByIdAsync(id);
//            return Response(result);
//        }

//        [HttpPut(Routing.Halaqas.Update)]
//        [SwaggerOperation(Summary = "Update a Halaqa", Description = "Updates an existing Halaqa, including Manhajs and Paths.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> UpdateAsync(
//            [FromRoute, SwaggerParameter("ID of the Halaqa to update", Required = true)] int id,
//            [FromBody, SwaggerParameter("Updated Halaqa data", Required = true)] UpdateHalaqaDto dto)
//        {
//            var result = await _halaqaService.UpdateAsync(id, dto);
//            return Response(result);
//        }

//        [HttpDelete(Routing.Halaqas.Delete)]
//        [SwaggerOperation(Summary = "Delete a Halaqa", Description = "Deletes a specific Halaqa by its ID.")]
//        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> DeleteAsync([FromRoute, SwaggerParameter("ID of the Halaqa to delete", Required = true)] int id)
//        {
//            var result = await _halaqaService.DeleteAsync(id);
//            return Response(result);
//        }
//        [HttpGet(Routing.Halaqas.Details)]
//        [SwaggerOperation(Summary = "Get Halaqa details by ID", Description = "Retrieves full details of a Halaqa including Manhajs, Paths, Students, Teacher, and Academic Year.")]
//        [ProducesResponseType(typeof(DetailsHalaqaDto), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
//        public async Task<IActionResult> DetailsAsync([FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id)
//        {
//            var result = await _halaqaService.DetailsAsync(id);
//            return Response(result);
//        }

//        [HttpGet(Routing.Halaqas.Exists)]
//        [SwaggerOperation(Summary = "Check if Halaqa exists by ID", Description = "Returns true if the Halaqa exists.")]
//        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
//        public async Task<IActionResult> ExistsAsync([FromRoute, SwaggerParameter("ID of the Halaqa", Required = true)] int id)
//        {
//            var result = await _halaqaService.HalaqaExistsAsync(id);
//            return Response(result);
//        }
//    }
//}
