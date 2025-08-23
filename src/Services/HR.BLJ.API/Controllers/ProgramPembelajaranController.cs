using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HR.BLJ.Application.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
namespace HR.BLJ.API.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/blj/v1/program-pembelajaran")]
    public class ProgramPembelajaranController : ControllerBase
    {
        private readonly IProgramPembelajaranService _programPembelajaranService;
        private readonly ILogger<ProgramPembelajaranController> _logger;

        public ProgramPembelajaranController(IProgramPembelajaranService programPembelajaranService, ILogger<ProgramPembelajaranController> logger)
        {
            _programPembelajaranService = programPembelajaranService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves the list of all available "nama" (names).
        /// </summary>
        /// <remarks>
        /// Returns a list of available names (nama).
        /// </remarks>
        /// <returns>A list of available names (nama).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("nama")]
        public async Task<IActionResult> GetNama()
        {
            _logger.LogInformation("Getting nama list");

            try
            {
                var data = await _programPembelajaranService.GetNamaAsync();
                var response = new
                {
                    success = true,
                    message = (data == null || data.Count == 0)
                ? "No data available"
                : "Success",
                    items = data
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving data");
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new List<string>()
                };

                return StatusCode(500, errorResponse);
            }
        }




    }
}
