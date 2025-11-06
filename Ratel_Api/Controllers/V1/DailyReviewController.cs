using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.DailyReviews;
using Ratel_Api.Entities;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("Daily review management endpoints")]
    public class DailyReviewController : AppControllerBase
    {
        private readonly IDailyReviewService _service;
        public DailyReviewController(IDailyReviewService service)
        {
            _service = service;
        }

        [HttpGet(DailyReviews.GetAll)]
        [SwaggerOperation(Summary = "Retrieve all daily review records")]
        [ProducesResponseType(typeof(IEnumerable<GetDailyReviewDto>), 200)]
        public async Task<IActionResult> GetAllAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] int? studentId = null, [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken ct = default)
        {
            var result = await _service.GetAllAsync(page, pageSize, from, to, ct);
            return Response(result);
        }

        [HttpGet(DailyReviews.GetById)]
        [SwaggerOperation(Summary = "Get daily review by ID")]
        [ProducesResponseType(typeof(GetDailyReviewDetailsDto), 200)]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id, CancellationToken ct = default)
        {
            return Response(await _service.GetByIdAsync(id, ct));
        }

        [HttpPost(DailyReviews.Add)]
        [SwaggerOperation(Summary = "Add a new daily review record")]
        [ProducesResponseType(typeof(GetDailyReviewDto), 201)]
        public async Task<IActionResult> AddAsync([FromBody] AddDailyReviewDto dto, CancellationToken ct = default)
        {
            return Response(await _service.AddAsync(dto, ct));
        }

        [HttpPut(DailyReviews.Update)]
        [SwaggerOperation(Summary = "Update a daily review record")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] UpdateDailyReviewDto dto, CancellationToken ct = default)
        {
            return Response(await _service.UpdateAsync(id, dto, ct));
        }

        [HttpDelete(DailyReviews.Delete)]
        [SwaggerOperation(Summary = "Delete a daily review record")]
        [ProducesResponseType(204)]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken ct = default)
        {
            return Response(await _service.DeleteAsync(id, ct));
        }
    }
}
