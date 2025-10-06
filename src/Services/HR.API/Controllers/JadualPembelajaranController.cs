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

        #region GetTahun(Tahun dropdown for search screen)
        /// <summary>
        /// Retrieves the list of all unique available "tahun" (years).
        /// Retrieves data for Tahun dropdown search screen
        /// </summary>
        /// <remarks>
        /// Returns A list of available years (tahun)
        /// </remarks>
        /// <returns>A list of available years (tahun)</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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
                    items = new List<int>()
                };

                return StatusCode(500, errorResponse);
            }
        }

        #endregion

        /// <summary>
        /// Retrieves the list of JadualPembelajaran records for a given ProgramPembelajaran Id.
        /// </summary>
        /// <remarks>
        /// Returns all records from the BLJ_JadualPembelajaran table 
        /// that are linked to the specified ProgramPembelajaran Id.
        /// </remarks>
        /// <param name="idProgramPembelajaran">The Id of the ProgramPembelajaran to filter JadualPembelajaran records by.</param>
        /// <returns>A list of JadualPembelajaran records.</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("program-pembelajaranId/{idProgramPembelajaran:int}")]
        public async Task<IActionResult> GetByProgramPembelajaranId(int idProgramPembelajaran)
        {
            _logger.LogInformation("Getting JadualPembelajaran list from BLJ_JadualPembelajaran for ProgramPembelajaran Id: {Id}", idProgramPembelajaran);

            try
            {
                var data = await _jadualPembelajaranService.GetByProgramPembelajaranIdAsync(idProgramPembelajaran);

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
                _logger.LogError(ex, "Error retrieving JadualPembelajaran for ProgramPembelajaran Id: {Id}", idProgramPembelajaran);
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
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
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create JadualPembelajaran: Failed to create record");
                return StatusCode(500, new { success = false, message = "Error", id = 0 });
            }
        }


        /// <summary>
        /// Get Jadual Pembelajaran by Id
        /// </summary>
        /// <param name="idJadual">The Id of Jadual Pembelajaran</param>
        /// <returns>Jadual Pembelajaran details</returns>
        [HttpGet("{idJadual}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int idJadual)
        {
            _logger.LogInformation("GetById: Called for IdJadual={Id}", idJadual);

            try
            {
                var result = await _jadualPembelajaranService.GetByIdAsync(idJadual);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found for IdJadual={idJadual}",
                        items = new JadualPembelajaranResponseDto()
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Success",
                    item = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetById: Failed for IdJadual={Id}", idJadual);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new JadualPembelajaranResponseDto()
                });
            }
        }

        /// <summary>
        /// Permanently delete a Jadual Pembelajaran by Id
        /// </summary>
        /// <param name="idJadual">The Id of Jadual Pembelajaran to delete</param>
        /// <returns>Status of the delete operation</returns>
        [HttpDelete("hard/{idJadual:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> HardDelete(int idJadual)
        {
            _logger.LogInformation("HardDelete: Called for IdJadual={Id}", idJadual);

            try
            {
                var deleted = await _jadualPembelajaranService.HardDeleteAsync(idJadual);

                if (!deleted)
                {
                    _logger.LogWarning("HardDelete: No record found for IdJadual={Id}", idJadual);
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found with IdJadual={idJadual}"
                    });
                }

                _logger.LogInformation("HardDelete: Successfully deleted record with IdJadual={Id}", idJadual);

                return Ok(new
                {
                    success = true,
                    message = $"Record with IdJadual={idJadual} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HardDelete: Failed to delete record with IdJadual={Id}", idJadual);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while deleting the record"
                });
            }
        }


        /// <summary>
        /// Soft delete a Jadual Pembelajaran by Id
        /// </summary>
        /// <param name="idJadual">The Id of Jadual Pembelajaran to delete</param>
        /// <returns>Status of the delete operation</returns>
        [HttpDelete("soft/{idJadual:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SoftDelete(int idJadual)
        {
            _logger.LogInformation("SoftDelete: Called for IdJadual={Id}", idJadual);

            try
            {
                var deleted = await _jadualPembelajaranService.SoftDeleteAsync(idJadual);

                if (!deleted)
                {
                    _logger.LogWarning("SoftDelete: No record found for IdJadual={Id}", idJadual);
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found with IdJadual={idJadual}"
                    });
                }

                _logger.LogInformation("SoftDelete: Successfully deleted record with IdJadual={Id}", idJadual);

                return Ok(new
                {
                    success = true,
                    message = $"Record with IdJadual={idJadual} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDelete: Failed to delete record with IdJadual={Id}", idJadual);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while deleting the record"
                });
            }
        }

    }
}
