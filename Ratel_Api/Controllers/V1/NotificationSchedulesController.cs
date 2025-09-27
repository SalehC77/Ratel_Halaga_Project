using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Dto.NotificationSchedule;
using Ratel_Api.Helpers;
using Ratel_Api.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Controllers.V1
{
    [SwaggerTag("NotificationSchedule management endpoints")]
    public class NotificationSchedulesController : AppControllerBase
    {
        private readonly INotificationScheduleService _service;

        public NotificationSchedulesController(INotificationScheduleService service)
        {
            _service = service;
        }

        //[HttpPost(NotificationSchedules.Add)]
        //[SwaggerOperation(Summary = "Add a new NotificationSchedule", Description = "Adds a new NotificationSchedule. Only one schedule is allowed per week.")]
        //[ProducesResponseType(typeof(GetNotificationScheduleDto), 201)]
        //[ProducesResponseType(typeof(ProblemDetails), 400)]
        //public async Task<IActionResult> AddAsync([FromBody, SwaggerParameter("NotificationSchedule data", Required = true)] AddNotificationScheduleDto dto)
        //{
        //    var managerUserId = GetCurrentUserId(); 
        //    return Response(await _service.AddAsync(managerUserId, dto));
        //}

        [HttpPut(NotificationSchedules.Update)]
        [SwaggerOperation(Summary = "Update NotificationSchedule", Description = "Updates the existing NotificationSchedule.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> UpdateAsync([FromRoute, SwaggerParameter("Schedule ID", Required = true)] int id,
                                                     [FromBody, SwaggerParameter("Updated data", Required = true)] UpdateNotificationScheduleDto dto)
        {
            return Response(await _service.UpdateAsync(id, dto));
        }

        [HttpDelete(NotificationSchedules.Delete)]
        [SwaggerOperation(Summary = "Delete NotificationSchedule", Description = "Deletes the existing NotificationSchedule.")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> DeleteAsync([FromRoute, SwaggerParameter("Schedule ID", Required = true)] int id)
        {
            return Response(await _service.DeleteAsync(id));
        }

        [HttpGet(NotificationSchedules.GetAll)]
        [SwaggerOperation(Summary = "Get the current NotificationSchedule", Description = "Retrieves the single NotificationSchedule if it exists.")]
        [ProducesResponseType(typeof(GetNotificationScheduleDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> GetCurrentAsync()
        {
            return Response(await _service.GetCurrentAsync());
        }
    }
}
