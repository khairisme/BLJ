using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HR.BLJ.Application.Interfaces;
using Swashbuckle.AspNetCore.Annotations;
using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
using HR.BLJ.Application.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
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

        #region GetRujProgramPembelajaran External Module come from TAJ_RujProgramPembelajaran(For Program Pembelajaran  radio button)

        /// <summary>
        /// Retrieves the list of all available "Ruj  Program Pembelajaran" (kod, name).
        /// Used for Program Pembelajaran  radio button 
        /// </summary>
        /// <remarks>
        /// Returns a list of available Ruj  Program Pembelajaran (kod, name).
        /// </remarks>

        /// <returns>A list of available Ruj  Program Pembelajaran(kod, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/program-pembelajaran")]
        public async Task<IActionResult> GetRujProgramPembelajaran()
        {
            _logger.LogInformation("Getting RujProgramPembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetRujProgramPembelajaran();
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




        #region GetPengkelasanPembelajaran External Module come from TAJ_RujPengkelasanPembelajaran (For Pengkelasan Pembelajaran dropdown)

        /// <summary>
        /// Retrieves the list of all available Pengkelasan Pembelajaran
        /// Retrives data for Pengkelasan Pembelajaran dropdown
        /// </summary>
        /// <remarks>
        /// Returns a list of available Pengkelasan Pembelajaran
        /// </remarks>
        /// <returns>A list of available Pengkelasan Pembelajaran.</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/pengkelasan-pembelajaran")]
        public async Task<IActionResult> GetPengkelasanPembelajaran()
        {
            _logger.LogInformation("Getting Pengkelasan Pembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetPengkelasanPembelajaranAsync();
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


        #region GetJenisPembelajaran External Module come from TAJ_RujKlusterProgramPembelajaran (For Jenis Pembelajaran dropdown)

        /// <summary>
        /// Retrieves the list of all available enis Pembelajaran
        /// Retrives data for Jenis Pembelajaran dropdown
        /// </summary>
        /// <remarks>
        /// Returns a list of available Jenis Pembelajaran
        /// </remarks>
        /// <returns>A list of available Jenis Pembelajaran.</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/jenis-pembelajaran")]
        public async Task<IActionResult> GetJenisPembelajaran()
        {
            _logger.LogInformation("Getting Jenis Pembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetJenisPembelajaranAsync();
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



        #region GetKategoriPembelajaran External Module come from TAJ_RujKategoriProgramPembelajaran(For Kategori Pembelajaran  dropdown)
        /// <summary>
        /// Retrieves the list of all available "kategori Pembelajaran" (RujKategoriProgramPembelajaranResponseDto).
        /// Retrieves data for Kategori Pembelajaran
        /// </summary>
        /// <remarks>
        /// Returns a list of available kategori Pembelajaran (RujKategoriProgramPembelajaranResponseDto).
        /// </remarks>
        /// <returns>A list of available kategori Pembelajaran (RujKategoriProgramPembelajaranResponseDto).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/kategori-pembelajaran")]
        public async Task<IActionResult> GetKategoriPembelajaran()
        {
            _logger.LogInformation("Getting KategoriPembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetKategoriPembelajaranAsync();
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

        #region GetSubKategoriPembelajaran External Module will come from TAJ_RujKategoriProgramPembelajaran(For Sub Kategori Pembelajaran dropdown)

        /// <summary>
        /// Retrieves the list of all available "sub Kategori Pembelajaran" (kod, name).
        /// Retrieves data for Sub Kategori Pembelajaran dropdown
        /// </summary>
        /// <remarks>
        /// Returns a list of available sub Kategori  Pembelajaran (kod, name).
        /// </remarks>
        /// <param name="kodKategoriProgramPembelajaranInduk">The kod of the Kategori Pembelajaran to filter sub categories.</param>
        /// <returns>A list of available sub Kategori  Pembelajaran (kod, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/sub-kategori-pembelajaran/{kodKategoriProgramPembelajaranInduk}")]
        public async Task<IActionResult> GetSubKategoriPembelajaran(string kodKategoriProgramPembelajaranInduk)
        {
            _logger.LogInformation("Getting Sub KategoriPembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetSubKategoriPembelajaranAsync(kodKategoriProgramPembelajaranInduk);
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

        #region GetBidangPengkhususan External Module will come from PDP_BidangPengkhususan(For Bidang Pengkhususan dropdown)

        /// <summary>
        /// Retrieves the list of all available "bidang Pengkhususan" (BidangPengkhususanResponseDto).
        /// Retrieves data for Bidang Pengkhususan dropdown
        /// </summary>
        /// <remarks>
        /// Returns a list of available bidang Pengkhususan (BidangPengkhususanResponseDto).
        /// </remarks>
        /// <returns>A list of available bidang Pengkhususan (BidangPengkhususanResponseDto).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("bidang-pengkhususan")]
        public async Task<IActionResult> GetBidangPengkhususan()
        {
            _logger.LogInformation("Getting BidangPengkhususan list");

            try
            {
                var data = await _programPembelajaranService.GetBidangPengkhususanAsync();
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
                    items = new List<BidangPengkhususanResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }
        #endregion

        #region GetSubBidangPengkhususan External Module come from PDP_BidangPengkhususan(For Sub Bidang Pengkhususan dropdown)

        /// <summary>
        /// Retrieves the list of all available "sub Bidang Pengkhususan" (kod, name).
        /// Retrieves data for Sub Bidang Pengkhususan dropdown
        /// </summary>
        /// <remarks>
        /// Returns a list of available sub Bidang Pengkhususan (kod, name).
        /// </remarks>
        /// <param name="kodInduk">The kod of the Bidang Pengkhususan to filter sub categories.</param>
        /// <returns>A list of available sub Bidang Pengkhususan (kod, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("sub-bidang-pengkhususan/{kodInduk}")]
        public async Task<IActionResult> GetSubBidangPengkhususan(string kodInduk)
        {
            _logger.LogInformation("Getting SubBidangPengkhususan list");

            try
            {
                var data = await _programPembelajaranService.GetSubBidangPengkhususanAsync(kodInduk);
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

        #region GetStrukturPembelajaran External Module come from TAJ_RujStrukturPembelajaran(For Struktur Pembelajaran dropdown)

        /// <summary>
        /// Retrieves the list of all available "Struktur Pembelajaran" (kod, name).
        /// Retrieves data for Struktur Pembelajaran dropdown
        /// </summary>
        /// <remarks>
        /// Returns a list of available Struktur Pembelajaran (kod, name).
        /// </remarks>
        /// <returns>A list of available Struktur Pembelajaran (kod, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/struktur-pembelajaran")]
        public async Task<IActionResult> GetStrukturPembelajaran()
        {
            _logger.LogInformation("Getting StrukturPembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetStrukturPembelajaranAsync();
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


        #region External Module

        /// <summary>
        /// Retrieves the list of all available "unit Organisasi" (UnitOrganisasResponseiDTO).
        /// </summary>
        /// <remarks>
        /// Returns a list of available unit Organisasi (UnitOrganisasResponseiDTO).
        /// </remarks>
        /// <returns>A list of available unit Organisasi (UnitOrganisasResponseiDTO).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("unit-organisasi/{agensiId}")]
        public async Task<IActionResult> GetUnitOrganisasi()
        {
            _logger.LogInformation("Getting SubBidangPengkhususan list");

            try
            {
                var data = await _programPembelajaranService.GetUnitOrganisasiAsync();
                var response = new
                {
                    success = true,
                    message = (data == null || data.Count() == 0)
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
                    items = new List<UnitOrganisasResponseiDTO>()
                };

                return StatusCode(500, errorResponse);
            }
        }

        #endregion

        #region External Module

        /// <summary>
        /// Retrieves the list of all available "rujStatus" (kod, name).
        /// </summary>
        /// <remarks>
        /// Returns a list of available rujStatus (kod, name).
        /// </remarks>
        /// <returns>A list of available rujStatus (kod, name).</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("rujukan/ruj-status")]
        public async Task<IActionResult> GetRujStatus()
        {
            _logger.LogInformation("Getting rujStatus list");

            try
            {
                var data = await _programPembelajaranService.GetRujStatusAsync();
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

        /// <summary>
        /// Search Program Pembelajaran
        /// </summary>
        /// <remarks>
        /// Search Program Pembelajaran
        /// </remarks>
        /// <param name="request">Search parameters</param>
        /// <returns>Created record details</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Search([FromBody] SenaraiRekodPembelajaranRequestDto request)
        {
            _logger.LogInformation("Search ProgramPembelajaran: Called");

            try
            {
                var data = await _programPembelajaranService.SearchAsync(request);

               _logger.LogInformation("Search ProgramPembelajaran: Success");

                var response = new
                {
                    success = true,
                    message = (data == null || data.TotalCount == 0)
                    ? "No data available"
                 : "Success",
                    items = data
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ProgramPembelajaran for  Request: {Request}", request);
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new PagedResult<SenaraiRekodPembelajaranResponseDto>()
                };

                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Retrieves the list of ProgramPembelajaran records for a given  Id.
        /// </summary>
        /// <remarks>
        /// Returns all records from the BLJ_ProgramPembelajaran table 
        /// that are linked to the specified  Id.
        /// </remarks>
        /// <param name="id">The Id  to filter ProgramPembelajaran records by.</param>
        /// <returns>A list of ProgramPembelajaran records.</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Getting ProgramPembelajaran list from BLJ_ProgramPembelajaran for  Id: {Id}", id);

            try
            {
                var data = await _programPembelajaranService.GetByIdAsync(id);

                var response = new
                {
                    success = true,
                    message = (data == null )
                 ? "No data available"
                 : "Success",
                    items = data
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ProgramPembelajaran for  Id: {Id}", id);
                var errorResponse = new
                {
                    success = false,
                    message = "Error retrieving data",
                    items = new ProgramPembelajaranResponseDto()
                };

                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Permanently delete a Program Pembelajaran by Id
        /// </summary>
        /// <param name="id">The Id of Program Pembelajaran to delete</param>
        /// <returns>Status of the delete operation</returns>
        [HttpDelete("soft/{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SoftDelete(int id)
        {
            _logger.LogInformation("SoftDelete: Called for Id={Id}", id);

            try
            {
                var deleted = await _programPembelajaranService.SoftDeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("HardDelete: No record found for Id={Id}", id);
                    return NotFound(new
                    {
                        success = false,
                        message = $"No record found with Id={id}"
                    });
                }

                _logger.LogInformation("SoftDelete: Successfully deleted record with Id={Id}", id);

                return Ok(new
                {
                    success = true,
                    message = $"Record with id={id} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDelete: Failed to delete record with Id={Id}", id);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error occurred while deleting the record"
                });
            }
        }




        #region ProgramPembelajaran Create 

        /// <summary>
        /// Create a new Program Pembelajaran record
        /// </summary>
        /// <param name="request">The data required to create Program Pembelajaran</param>
        /// <returns>Created record details</returns>
        /// 
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] ProgramPembelajaranCreateDto request)
        {
            _logger.LogInformation("Create ProgramPembelajaran: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create ProgramPembelajaran: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _programPembelajaranService.CreateAsync(request);

                _logger.LogInformation("Create ProgramPembelajaran: Successfully created record with Id {Id}", result);

                return StatusCode(StatusCodes.Status201Created, new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create ProgramPembelajaran: Failed to create record");
                return StatusCode(500, new { success = false, message = "Error", id = 0 });
            }
        }

        #endregion


        /// <summary>
        /// Update Program Pembelajaran Agensi Penganjur record
        /// </summary>
        /// <param name="request">The data required to update Program Pembelajaran Agensi Penganjur</param>
        /// <returns>Updated record details</returns>
        [HttpPost("update-agensi-penganjur")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAgensiPenganjur([FromBody] UpdateAgensiPenganjurDto request)
        {
            _logger.LogInformation("Update ProgramPembelajaran AgensiPenganjur: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Update ProgramPembelajaran AgensiPenganjur: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _programPembelajaranService.UpdateAgensiPenganjurAsync(request);

                _logger.LogInformation("Update ProgramPembelajaran AgensiPenganjur: Successfully updated record with Id {Id}", result);

                return Ok(new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update ProgramPembelajaran AgensiPenganjur: Failed to update record");
                return StatusCode(500, new { success = false, message = "Error", id = 0 });
            }
        }

        /// <summary>
        /// Update Program Pembelajaran Pengendali record
        /// </summary>
        /// <param name="request">The data required to update Program Pembelajaran Pengendali</param>
        /// <returns>Updated record details</returns>
        [HttpPost("update-pengendali")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdatePengendali([FromBody] UpdatePengendaliDto request)
        {
            _logger.LogInformation("Update ProgramPembelajaran Pengendali: Called");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Update ProgramPembelajaran Pengendali: Invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _programPembelajaranService.UpdatePengendaliAsync(request);

                _logger.LogInformation("Update ProgramPembelajaran Pengendali: Successfully updated record with Id {Id}", result);

                return Ok(new
                {
                    success = true,
                    message = "Success",
                    id = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update ProgramPembelajaran Pengendali: Failed to update record");
                return StatusCode(500, new { success = false, message = "Error", id = 0 });
            }
        }


        /// <summary>
        /// validate duplicate kod pembelajaran
        /// </summary>
        /// <param name="kodPembelajaran"></param>
        /// <returns>Return  Program Pembelajaran ID</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("val-kod-pembelajaran/{kodPembelajaran}")]
        public async Task<IActionResult> CheckDuplicateKodPembelajaran(string kodPembelajaran )
        {
            _logger.LogInformation("Check DuplicateKodPembelajaran: Called");
            try
            {
                var data = await _programPembelajaranService.CheckDuplicateKodPembelajaranAsync(kodPembelajaran);

                var response = new
                {
                    success = true,
                    message = data == 0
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
                    items = 0
                };

                return StatusCode(500, errorResponse);
            }
        }

        #region GetKodPembelajaran(Kod Pembelajaran dropdown for search screen)
        /// <summary>
        /// Retrieves the list of all unique available "KodPembelajaran"
        /// Retrieves data for KodPembelajaran dropdown for search screen
        /// </summary>
        /// <remarks>
        /// Returns A list of available KodPembelajaran
        /// </remarks>
        /// <returns>A list of available KodPembelajaran</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("kod-pembelajaran")]
        public async Task<IActionResult> GetKodPembelajaran()
        {
            _logger.LogInformation("Getting KodPembelajaran list");

            try
            {
                var data = await _programPembelajaranService.GetKodPembelajaranAsync();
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
        #endregion
    }
}
