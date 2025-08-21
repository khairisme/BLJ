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
    [Route("api/blj/v1/jadual-pembelajaran")]
    public class JadualPembelajaranController : ControllerBase
    {
        private readonly IJadualPembelajaranService _jadualPembelajaranService;
        private readonly ILogger<JadualPembelajaranController> _logger;

        public JadualPembelajaranController(IJadualPembelajaranService jadualPembelajaranService, ILogger<JadualPembelajaranController> logger)
        {
            _jadualPembelajaranService = jadualPembelajaranService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves the list of all unique available "tahun" (years).
        /// </summary>
        /// <remarks>
        /// Returns A list of available years (tahun)
        /// </remarks>
        /// <returns>A list of available years (tahun)</returns>
        /// <response code="200">Returns the list of tahun successfully</response>
        /// <response code="500">If there was a server error while retrieving the data</response>
        [HttpGet("tahun")]
        public async Task<IActionResult> GetTahun()
        {
            _logger.LogInformation("Getting tahun list");

            try
            {
                var data = await _jadualPembelajaranService.GetTahunAsync();
                var response = new
                {
                    success = true,
                    message = "Success",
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
                    message = "Error",
                    items = new List<int>()
                };

                return StatusCode(500, errorResponse);
            }
        }


        /// <summary>
        /// Retrieves the list of all JadualPembelajaran
        /// </summary>
        /// <remarks>
        /// Returns list of  JadualPembelajaran
        /// </remarks>
        /// <returns>Returns list of  JadualPembelajaran</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]    
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Getting JadualPembelajaran list");

            try
            {
                var data = await _jadualPembelajaranService.GetAllAsync();
                var response = new
                {
                    success = true,
                    message = "Success",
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
                    message = "Error",
                    items = new List<JadualPembelajaranResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Create a new Jadual Pembelajaran record
        /// </summary>
        /// <param name="request">The data required to create Jadual Pembelajaran</param>
        /// <returns>Created record details</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] JadualPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("Create JadualPembelajaran: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create JadualPembelajaran: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _jadualPembelajaranService.CreateAsync(request);

                _logger.LogInformation("Create JadualPembelajaran: Successfully created record with Id {Id}", result);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    success = true,
                    message = "success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create JadualPembelajaran: Failed to create record");
                return StatusCode(500, new { success = false, message = "Error",id= 0});
            }
        }
    }
}
