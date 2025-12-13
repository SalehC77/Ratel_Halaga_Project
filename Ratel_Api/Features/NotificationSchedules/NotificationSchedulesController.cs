using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Features.NotificationSchedules.NotificationScheduleDto;
using Ratel_Api.Shared;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Shared.Helpers.Routing;

namespace Ratel_Api.Features.NotificationSchedules
{
    [SwaggerTag("NotificationSchedule management endpoints")]
    public class NotificationSchedulesController : AppControllerBase
    {
        private readonly INotificationScheduleService _service;

        public NotificationSchedulesController(INotificationScheduleService service)
        {
            _service = service;
        }

        [HttpGet(NotificationSchedule.GetCurrent)]
        [SwaggerOperation(Summary = "Get the current NotificationSchedule", Description = "Retrieves the single NotificationSchedule if it exists.")]
        [ProducesResponseType(typeof(GetNotificationScheduleDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetCurrentAsync()
        {
            return Response(await _service.GetCurrentAsync());
        }

        [HttpPost(NotificationSchedule.Add)]
        [SwaggerOperation(Summary = "Add a new NotificationSchedule", Description = "Adds a new NotificationSchedule. Only one schedule is allowed per week.")]
        [ProducesResponseType(typeof(GetNotificationScheduleDto), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> AddAsync([FromBody, SwaggerParameter("NotificationSchedule data", Required = true)] AddNotificationScheduleDto dto)
        {
            return Response(await _service.AddAsync(dto));
        }


        [HttpPut(NotificationSchedule.Update)]
        [SwaggerOperation(Summary = "Update NotificationSchedule", Description = "Updates the existing NotificationSchedule.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync([FromRoute, SwaggerParameter("Schedule ID", Required = true)] int id,
                                                     [FromBody, SwaggerParameter("Updated data", Required = true)] UpdateNotificationScheduleDto dto)
        {
            return Response(await _service.UpdateAsync(id, dto));
        }

        [HttpDelete(NotificationSchedule.Delete)]
        [SwaggerOperation(Summary = "Delete NotificationSchedule", Description = "Deletes the existing NotificationSchedule.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync([FromRoute, SwaggerParameter("Schedule ID", Required = true)] int id)
        {
            return Response(await _service.DeleteAsync(id));
        }

    }
}
