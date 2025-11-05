using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.DailyMemorizations;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static Ratel_Api.Helpers.Routing;


namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Daily memorization management endpoints")]
    public class DailyMemorizationController : AppControllerBase
    {
        private readonly IDailyMemorizationService _service;
        public DailyMemorizationController(IDailyMemorizationService service)
        {
            _service = service;
        }


        [HttpGet(DailyMemorization.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all daily memorization records")]
        [ProducesResponseType(typeof(IEnumerable<GetDailyMemorizationDto>), 200)]
        public async Task<IActionResult> GetAllAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? studentId = null, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null, CancellationToken ct = default)
        {
            var result = await _service.GetAllAsync(page, pageSize, studentId, from, to, ct);
            return Response(result);
        }


        [HttpGet(DailyMemorization.GetById)]
        [SwaggerOperation(Summary = "Get daily memorization by ID")]
        [ProducesResponseType(typeof(GetDailyMemorizationDetailsDto), 200)]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id, CancellationToken ct = default)
        {
            return Response(await _service.GetByIdAsync(id, ct));
        }



        [HttpPost(DailyMemorization.Add)]
        [SwaggerOperation(Summary = "Add a new daily memorization record")]
        [ProducesResponseType(typeof(GetDailyMemorizationDto), 201)]
        public async Task<IActionResult> AddAsync([FromBody] AddDailyMemorizationDto dto, CancellationToken ct = default)
        {
            return Response(await _service.AddAsync(dto, ct));
        }


        [HttpPut(DailyMemorization.Update)]
        [SwaggerOperation(Summary = "Update a daily memorization record")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] UpdateDailyMemorizationDto dto, CancellationToken ct = default)
        {
            return Response(await _service.UpdateAsync(id, dto, ct));
        }


        [HttpDelete(DailyMemorization.Delete)]
        [SwaggerOperation(Summary = "Delete a daily memorization record")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken ct = default)
        {
            return Response(await _service.DeleteAsync(id, ct));
        }
    }
}
