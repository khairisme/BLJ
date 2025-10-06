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
    [Route("api/blj/v1/kompetensi-pembelajaran")]
    public class KompetensiPembelajaranController : ControllerBase
    {
        private readonly IKompetensiPembelajaranService _kompetensiPembelajaranService;
        private readonly ILogger<KompetensiPembelajaranController> _logger;

        public KompetensiPembelajaranController(IKompetensiPembelajaranService kompetensiPembelajaranService, ILogger<KompetensiPembelajaranController> logger)
        {
            _kompetensiPembelajaranService = kompetensiPembelajaranService;
            _logger = logger;
        }



        /// <summary>
        /// Retrieves the list of KompetensiPembelajaran records for a given ProgramPembelajaran Id.
        /// </summary>
        /// <remarks>
        /// Returns all records from the BLJ_KompetensiPembelajaran table 
        /// that are linked to the specified ProgramPembelajaran Id.
        /// </remarks>
        /// <param name="idProgramPembelajaran">The Id of the ProgramPembelajaran to filter KompetensiPembelajaran records by.</param>
        /// <returns>A list of KompetensiPembelajaran records.</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("program-pembelajaranId/{idProgramPembelajaran:int}")]
        public async Task<IActionResult> GetByProgramId(int idProgramPembelajaran)
        {
            _logger.LogInformation("Getting KompetensiPembelajaran list from BLJ_KompetensiPembelajaran for ProgramPembelajaran Id: {Id}", idProgramPembelajaran);

            try
            {
                var data = await _kompetensiPembelajaranService.GetByProgramPembelajaranIdAsync(idProgramPembelajaran);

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
                _logger.LogError(ex, "Error retrieving KompetensiPembelajaran for ProgramPembelajaran Id: {Id}", idProgramPembelajaran);
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new List<KompetensiPembelajaranResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }


        /// <summary>
        /// Get Kompetensi Pembelajaran by Id
        /// </summary>
        /// <param name="idKompetensi">The Id of Kompetensi Pembelajaran</param>
        /// <returns>Kompetensi Pembelajaran details</returns>
        [HttpGet("{idKompetensi}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int idKompetensi)
        {
            _logger.LogInformation("GetById: Called for IdKompetensi={Id}", idKompetensi);

            try
            {
                var result = await _kompetensiPembelajaranService.GetByIdAsync(idKompetensi);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found for IdKompetensi={idKompetensi}",
                        items = new KompetensiPembelajaranResponseDto()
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
                _logger.LogError(ex, "GetById: Failed for IdKompetensi={Id}", idKompetensi);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new KompetensiPembelajaranResponseDto()
                });
            }
        }




        /// <summary>
        /// Soft delete a Kompetensi Pembelajaran by Id
        /// </summary>
        /// <param name="idKompetensi">The Id of Kompetensi Pembelajaran to delete</param>
        /// <returns>Status of the delete operation</returns>
        [HttpDelete("soft/{idKompetensi:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SoftDelete(int idKompetensi)
        {
            _logger.LogInformation("SoftDelete: Called for IdKompetensi={Id}", idKompetensi);

            try
            {
                var deleted = await _kompetensiPembelajaranService.SoftDeleteAsync(idKompetensi);

                if (!deleted)
                {
                    _logger.LogWarning("SoftDelete: No record found for IdKompetensi={Id}", idKompetensi);
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found with IdKompetensi={idKompetensi}"
                    });
                }

                _logger.LogInformation("SoftDelete: Successfully deleted record with IdKompetensi={Id}", idKompetensi);

                return Ok(new
                {
                    success = true,
                    message = $"Record with IdKompetensi={idKompetensi} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDelete: Failed to delete record with IdKompetensi={Id}", idKompetensi);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while deleting the record"
                });
            }
        }


        /// <summary>
        /// Create a new Kompetensi Pembelajaran record
        /// </summary>
        /// <param name="request">The data required to create Kompetensi Pembelajaran</param>
        /// <returns>Created record details</returns>
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] KompetensiPembelajaranRequestDto request)
        {
            _logger.LogInformation("Create KompetensiPembelajaran: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create KompetensiPembelajaran: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _kompetensiPembelajaranService.CreateAsync(request);

                _logger.LogInformation("Create KompetensiPembelajaran: Successfully created record with Id {Id}", result);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create KompetensiPembelajaran: Failed to create record");
                return StatusCode(500, new { success = false, message = "Error", id = 0 });
            }
        }


        #region External Module

        /// <summary>
        /// Retrieves the list of all available "RujJenis Kompetensi" (id, name).
        /// </summary>
        /// <remarks>
        /// Returns a list of available RujJenisKompetensi (id, name).
        /// </remarks>
        /// <returns>A list of available RujJenisKompetensi (id, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/ruj-jenis-kompetensi")]
        public async Task<IActionResult> GetRujJenisKompetensi()
        {
            _logger.LogInformation("Getting RujJenisKompetensi list");

            try
            {
                var data = await _kompetensiPembelajaranService.GetRujJenisKompetensiAsync();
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
                    items = new List<ExternalPDPResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }
        #endregion


        #region External Module

        /// <summary>
        /// Retrieves the list of all available "Kompetensi" (id, name).
        /// </summary>
        /// <remarks>
        /// Returns a list of available Kompetensi (id, name).
        /// </remarks>
        /// <returns>A list of available Kompetensi (id, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("kompetensi")]
        public async Task<IActionResult> GetKompetensi()
        {
            _logger.LogInformation("Getting Kompetensi list");

            try
            {
                var data = await _kompetensiPembelajaranService.GetKompetensiAsync();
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
                    items = new List<ExternalPDPResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }
        #endregion


        #region External Module

        /// <summary>
        /// Retrieves the list of all available "Ruj Skala Kompetensi" (id, name).
        /// </summary>
        /// <remarks>
        /// Returns a list of available RujSkalaKompetensi (id, name).
        /// </remarks>
        /// <returns>A list of available RujSkalaKompetensi (id, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/ruj-skala-kompetensi")]
        public async Task<IActionResult> GetRujSkalaKompetensi()
        {
            _logger.LogInformation("Getting RujSkalaKompetensi list");

            try
            {
                var data = await _kompetensiPembelajaranService.GetRujSkalaKompetensiAsync();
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
                    items = new List<ExternalPDPResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }
        #endregion
    }
}
