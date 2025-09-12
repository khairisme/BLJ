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
    [Route("api/blj/v1/dokumen-sokongan")]
    public class DokumenSokonganController : ControllerBase
    {
        private readonly IDokumenSokonganService _DokumenSokonganService;
        private readonly ILogger<DokumenSokonganController> _logger;

        public DokumenSokonganController(IDokumenSokonganService DokumenSokonganService, ILogger<DokumenSokonganController> logger)
        {
            _DokumenSokonganService = DokumenSokonganService;
            _logger = logger;
        }



        /// <summary>
        /// Retrieves the list of DokumenSokongan records for a given RekodPembelajaran Id.
        /// </summary>
        /// <remarks>
        /// Returns all records from the BLJ_DokumenSokongan table 
        /// that are linked to the specified RekodPembelajaran Id.
        /// </remarks>
        /// <param name="idRekodPembelajaran">The Id of the RekodPembelajaran to filter DokumenSokongan records by.</param>
        /// <returns>A list of DokumenSokongan records.</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("program-pembelajaranId/{idRekodPembelajaran:int}")]
        public async Task<IActionResult> GetByRekodPembelajaranId(int idRekodPembelajaran)
        {
            _logger.LogInformation("Getting DokumenSokongan list from BLJ_DokumenSokongan for RekodPembelajaran Id: {Id}", idRekodPembelajaran);

            try
            {
                var data = await _DokumenSokonganService.GetByRekodPembelajaranIdAsync(idRekodPembelajaran);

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
                _logger.LogError(ex, "Error retrieving DokumenSokongan for RekodPembelajaran Id: {Id}", idRekodPembelajaran);
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new List<DokumenSokonganResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }


        /// <summary>
        /// Get Dokumen Sokongan by Id
        /// </summary>
        /// <param name="idDokumen">The Id of Dokumen Sokongan</param>
        /// <returns>Dokumen Sokongan details</returns>
        [HttpGet("{idDokumen}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int idDokumen)
        {
            _logger.LogInformation("GetById: Called for IdDokumen={Id}", idDokumen);

            try
            {
                var result = await _DokumenSokonganService.GetByIdAsync(idDokumen);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found for IdDokumen={idDokumen}",
                        items = new DokumenSokonganResponseDto()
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
                _logger.LogError(ex, "GetById: Failed for IdDokumen={Id}", idDokumen);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new DokumenSokonganResponseDto()
                });
            }
        }




        /// <summary>
        /// Soft delete a Dokumen Sokongan by Id
        /// </summary>
        /// <param name="idDokumen">The Id of Dokumen Sokongan to delete</param>
        /// <returns>Status of the delete operation</returns>
        [HttpDelete("soft/{idDokumen:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SoftDelete(int idDokumen)
        {
            _logger.LogInformation("SoftDelete: Called for IdDokumen={Id}", idDokumen);

            try
            {
                var deleted = await _DokumenSokonganService.SoftDeleteAsync(idDokumen);

                if (!deleted)
                {
                    _logger.LogWarning("SoftDelete: No record found for IdDokumen={Id}", idDokumen);
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found with IdDokumen={idDokumen}"
                    });
                }

                _logger.LogInformation("SoftDelete: Successfully deleted record with IdDokumen={Id}", idDokumen);

                return Ok(new
                {
                    success = true,
                    message = $"Record with IdDokumen={idDokumen} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDelete: Failed to delete record with IdDokumen={Id}", idDokumen);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while deleting the record"
                });
            }
        }


        /// <summary>
        /// Upload a new Dokumen Sokongan record
        /// </summary>
        /// <param name="request">The data required to create Dokumen Sokongan</param>
        /// <returns>Created record details</returns>
        [HttpPost("upload-dokumen")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UploadDokumen([FromForm] DokumenSokonganRequestDto request)
        {
            _logger.LogInformation("UploadDokumen DokumenSokongan: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("UploadDokumen DokumenSokongan: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _DokumenSokonganService.UploadDokumenAsync(request);

                _logger.LogInformation("UploadDokumen DokumenSokongan: Successfully created record with Id {Id}", result);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UploadDokumen DokumenSokongan: Failed to create record");
                return StatusCode(500, new { success = false, message = "Error", id = 0 });
            }
        }

        #region External Module

        /// <summary>
        /// Retrieves the list of all available "Ruj kategori dokumen" (kod, name).
        /// </summary>
        /// <remarks>
        /// Returns a list of available Rujkategoridokumen (id, name).
        /// </remarks>
        /// <returns>A list of available Rujkategoridokumen (id, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/ruj-kategori-dokumen")]
        public async Task<IActionResult> GetRujkategoridokumen()
        {
            _logger.LogInformation("Getting Rujkategoridokumen list");

            try
            {
                var data = await _DokumenSokonganService.GetRujkategoridokumenAsync();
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
                    items = new List<ExternalResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }
        #endregion
    }
}
