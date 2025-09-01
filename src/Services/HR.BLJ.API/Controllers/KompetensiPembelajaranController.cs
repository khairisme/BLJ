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
        [HttpGet("{idProgramPembelajaran:int}")]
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

    }
}
