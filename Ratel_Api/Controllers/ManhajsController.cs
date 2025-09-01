using Microsoft.AspNetCore.Mvc;
using Ratel_Api.AppMetaData;
using Ratel_Api.Dto.Manahj;
using Ratel_Api.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Controllers
{
    [SwaggerTag("Manhajs management endpoints")]
    [Route(Routing.Manhajs.Prefix)]
    public class ManhajsController : AppControllerBase
    {
        private readonly ManhajService _manhajService;

        public ManhajsController(ManhajService manhajService)
        {
            _manhajService = manhajService;
        }

        [HttpGet(Routing.Manhajs.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all Manhajs", Description = "Retrieves all Manhajs in the system.")]
        [ProducesResponseType(typeof(IEnumerable<GetManhajDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetAllAsync()
        {
            return Response(await _manhajService.GetAllAsync());
        }

        [HttpGet(Routing.Manhajs.GetById)]
        [SwaggerOperation(Summary = "Get Manhaj by ID", Description = "Retrieve a Manhaj by its ID.")]
        [ProducesResponseType(typeof(GetManhajDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetByIdAsync([FromRoute, SwaggerParameter("Manhaj ID", Required = true)] int id)
        {
            return Response(await _manhajService.GetByIdAsync(id));
        }

        [HttpPost(Routing.Manhajs.Add)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(Summary = "Add a new Manhaj", Description = "Adds a new Manhaj including optional PDF and image.")]
        [ProducesResponseType(typeof(GetManhajDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync(
            [FromForm, SwaggerParameter("Manhaj data", Required = true)] AddManhajDto dto,
            [FromForm, SwaggerParameter("PDF file")] IFormFile pdfFile,
            [FromForm, SwaggerParameter("Image file")] IFormFile imageFile)
        {
            return Response(await _manhajService.AddAsync(dto, pdfFile, imageFile));
        }

        [HttpPut(Routing.Manhajs.Update)]
        [Consumes("multipart/form-data")]
        [SwaggerOperation(Summary = "Update Manhaj", Description = "Updates an existing Manhaj including optional PDF and image.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute, SwaggerParameter("Manhaj ID to update", Required = true)] int id,
            [FromForm, SwaggerParameter("Updated Manhaj data", Required = true)] UpdateManhajDto dto,
            [FromForm, SwaggerParameter("PDF file")] IFormFile pdfFile,
            [FromForm, SwaggerParameter("Image file")] IFormFile imageFile)
        {
            return Response(await _manhajService.UpdateAsync(id, dto, pdfFile, imageFile));
        }

        [HttpDelete(Routing.Manhajs.Delete)]
        [SwaggerOperation(Summary = "Delete Manhaj", Description = "Deletes a specific Manhaj by ID.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync([FromRoute, SwaggerParameter("Manhaj ID", Required = true)] int id)
        {
            return Response(await _manhajService.DeleteAsync(id));
        }

        [HttpGet(Routing.Manhajs.Details)]
        [SwaggerOperation(Summary = "Get Manhaj details", Description = "Retrieve Manhaj details including associated Halaqas.")]
        [ProducesResponseType(typeof(GetManhajDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DetailsAsync([FromRoute, SwaggerParameter("Manhaj ID", Required = true)] int id)
        {
            return Response(await _manhajService.DetailsAsync(id));
        }
        [HttpGet(Routing.Manhajs.Exists)]
        [SwaggerOperation(Summary = "Check if a Manhaj exists", Description = "Checks if a Manhaj exists by ID.")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExistsAsync([FromRoute, SwaggerParameter("Manhaj ID", Required = true)] int id)
        {
            var result = await _manhajService.ExistsAsync(id);
            return Response(result);
        }
    }



}
