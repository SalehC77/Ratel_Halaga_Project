using Microsoft.AspNetCore.Mvc;
using Ratel_Api.Shared;
using Ratel_Api.Shared.Helpers;
using Swashbuckle.AspNetCore.Annotations;

namespace Ratel_Api.Features.Homes
{
    [SwaggerTag("Endpoints for Home ")]
    public class HomeController : AppControllerBase
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet(Routing.Home.summary)]
        [SwaggerOperation(Summary = "Get home page info")]
        public async Task<IActionResult> GetSummary()
        {
            return Response(await _homeService.GetSummaryAsync());
        }
    }
}
