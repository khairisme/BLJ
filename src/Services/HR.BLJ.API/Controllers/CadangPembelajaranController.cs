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
    [Route("api/blj/v1/cadang-pembelajaran")]
    public class CadangPembelajaranController : ControllerBase
    {
        private readonly ICadangPembelajaranService _cadangPembelajaranService;
        private readonly ILogger<CadangPembelajaranController> _logger;

        public CadangPembelajaranController(ICadangPembelajaranService cadangPembelajaranService, ILogger<CadangPembelajaranController> logger)
        {
            _cadangPembelajaranService = cadangPembelajaranService;
            _logger = logger;
        }

        #region Create Cadang Pembelajaran 
        /// <summary>
        /// Create a new Cadang Pembelajaran record
        /// </summary>
        /// <param name="request">The data required to create Cadang Pembelajaran</param>
        /// <returns>Created record details</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CadangPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("Create CadangPembelajaran: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create CadangPembelajaran: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _cadangPembelajaranService.CreateAsync(request);

                _logger.LogInformation("Create CadangPembelajaran: Successfully created record with Id {Id}", result);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create CadangPembelajaran: Failed to create record");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error",
                    id = 0
                });
            }
        }
        #endregion


    }
}
