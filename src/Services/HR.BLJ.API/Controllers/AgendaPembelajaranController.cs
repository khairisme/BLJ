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
    [Route("api/BLJ/v1/agenda-pembelajaran")]
    public class AgendaPembelajaranController : ControllerBase
    {
        private readonly IAgendaPembelajaranService _agendaPembelajaranService;
        private readonly ILogger<AgendaPembelajaranController> _logger;

        public AgendaPembelajaranController(IAgendaPembelajaranService agendaPembelajaranService, ILogger<AgendaPembelajaranController> logger)
        {
            _agendaPembelajaranService = agendaPembelajaranService;
            _logger = logger;
        }



        /// <summary>
        /// Retrieves the list of all AgendaPembelajaran
        /// </summary>
        /// <remarks>
        /// Returns list of AgendaPembelajaran
        /// </remarks>
        /// <returns>Returns list of AgendaPembelajaran</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Getting AgendaPembelajaran list");

            try
            {
                var data = await _agendaPembelajaranService.GetAllAsync();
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
                _logger.LogError(ex, "Error retrieving AgendaPembelajaran data");
                var errorResponse = new
                {
                    success = false,
                    message = "Error",
                    items = new List<AgendaPembelajaranResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }


        /// <summary>
        /// Create a new Agenda Pembelajaran record
        /// </summary>
        /// <param name="request">The data required to create Agenda Pembelajaran</param>
        /// <returns>Created record details</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] AgendaPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("Create AgendaPembelajaran: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create AgendaPembelajaran: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _agendaPembelajaranService.CreateAsync(request);

                _logger.LogInformation("Create AgendaPembelajaran: Successfully created record with Id {Id}", result);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create AgendaPembelajaran: Failed to create record");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error",
                    id = 0
                });
            }
        }

    }
}
