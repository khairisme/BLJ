using Microsoft.AspNetCore.Mvc;

namespace HR.BLJ.API.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok("Healthy");
        }
    }

}
