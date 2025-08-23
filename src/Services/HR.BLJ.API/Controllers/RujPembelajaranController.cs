using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HR.BLJ.Application.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
using HR.BLJ.Application.Services;
namespace HR.BLJ.API.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/blj/v1/ruj-pembelajaran")]
    public class RujPembelajaranController : ControllerBase
    {
        private readonly IRujPembelajaranService _rujPembelajaranService;
        private readonly ILogger<RujPembelajaranController> _logger;

        public RujPembelajaranController(IRujPembelajaranService rujPembelajaranService, ILogger<RujPembelajaranController> logger)
        {
            _rujPembelajaranService = rujPembelajaranService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves the list of all RujPembelajaran
        /// </summary>
        /// <remarks>
        /// Returns list of RujPembelajaran
        /// </remarks>
        /// <returns>Returns list of RujPembelajaran</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Getting RujPembelajaran list");

            try
            {
                var data = await _rujPembelajaranService.GetAllAsync();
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
                _logger.LogError(ex, "Error retrieving RujPembelajaran data");
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new List<RujPembelajaranResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }

    }
}
