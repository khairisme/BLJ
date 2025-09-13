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
    [Route("api/blj/v1/agenda-pembelajaran")]
    public class AgendaPembelajaranController : ControllerBase
    {
        //private readonly IAgendaPembelajaranService _agendaPembelajaranService;
        //private readonly ILogger<AgendaPembelajaranController> _logger;

        //public AgendaPembelajaranController(IAgendaPembelajaranService agendaPembelajaranService, ILogger<AgendaPembelajaranController> logger)
        //{
        //    _agendaPembelajaranService = agendaPembelajaranService;
        //    _logger = logger;
        //}



        ///// <summary>
        ///// Retrieves the list of AgendaPembelajaran by IdJadual
        ///// </summary>
        ///// <remarks>
        ///// Returns list of AgendaPembelajaran for a given IdJadual
        ///// </remarks>
        ///// <param name="idJadual">The Id of the Jadual Pembelajaran</param>
        ///// <returns>Returns list of AgendaPembelajaran</returns>
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //[HttpGet("id-jadual/{idJadual:int}")]
        //public async Task<IActionResult> GetByIdJadual(int idJadual)
        //{
        //    _logger.LogInformation("Getting AgendaPembelajaran list for IdJadual={Id}", idJadual);

        //    try
        //    {
        //        var data = await _agendaPembelajaranService.GetByIdJadualAsync(idJadual);

        //        var response = new
        //        {
        //            success = true,
        //            message = (data == null || data.Count == 0)
        //       ? "No data available"
        //       : "Success",
        //            items = data
        //        };

        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving AgendaPembelajaran data for IdJadual={Id}", idJadual);

        //        var errorResponse = new
        //        {
        //            success = false,
        //            message = "Error retrieving data",
        //            items = new List<AgendaPembelajaranResponseDto>()
        //        };

        //        return StatusCode(500, errorResponse);
        //    }
        //}



        ///// <summary>
        ///// Create a new Agenda Pembelajaran record
        ///// </summary>
        ///// <param name="request">The data required to create Agenda Pembelajaran</param>
        ///// <returns>Created record details</returns>
        //[HttpPost]
        //[ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> Create([FromBody] AgendaPembelajaranCreateRequestDto request)
        //{
        //    _logger.LogInformation("Create AgendaPembelajaran: Called");

        //    if (!ModelState.IsValid)
        //    {
        //        _logger.LogWarning("Create AgendaPembelajaran: Invalid model state");
        //        return BadRequest(ModelState);
        //    }

        //    try
        //    {
        //        var result = await _agendaPembelajaranService.CreateAsync(request);

        //        _logger.LogInformation("Create AgendaPembelajaran: Successfully created record with Id {Id}", result);

        //        return StatusCode(StatusCodes.Status201Created, new
        //        {
        //            success = true,
        //            message = "Success",
        //            id = result
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Create AgendaPembelajaran: Failed to create record");
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "Error",
        //            id = 0
        //        });
        //    }
        //}

       
        ///// <summary>
        ///// Get Agenda Pembelajaran by Id
        ///// </summary>
        ///// <param name="idAgenda">The Id of Agenda Pembelajaran</param>
        ///// <returns>Agenda Pembelajaran details</returns>
        //[HttpGet("{idAgenda}")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> GetById(int idAgenda)
        //{
        //    _logger.LogInformation("GetById: Called for IdAgenda={Id}", idAgenda);

        //    try
        //    {
        //        var result = await _agendaPembelajaranService.GetByIdAsync(idAgenda);

        //        if (result == null)
        //        {
        //            return NotFound(new
        //            {
        //                success = false,
        //                message = $"No record found for IdAgenda={idAgenda}",
        //                item = new AgendaPembelajaranResponseDto()
        //            });
        //        }

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Success",
        //            item = result
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "GetById: Failed for IdAgenda={Id}", idAgenda);
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "Error retrieving data",
        //            item = (AgendaPembelajaranResponseDto?)null
        //        });
        //    }
        //}


        ///// <summary>
        ///// Soft delete a Agenda Pembelajaran by Id
        ///// </summary>
        ///// <param name="idAgenda">The Id of Agenda Pembelajaran to delete</param>
        ///// <returns>Status of the delete operation</returns>
        //[HttpDelete("soft/{idAgenda:int}")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> SoftDelete(int idAgenda)
        //{
        //    _logger.LogInformation("SoftDelete: Called for IdAgenda={Id}", idAgenda);

        //    try
        //    {
        //        var deleted = await _agendaPembelajaranService.SoftDeleteAsync(idAgenda);

        //        if (!deleted)
        //        {
        //            _logger.LogWarning("SoftDelete: No record found for IdAgenda={Id}", idAgenda);
        //            return NotFound(new
        //            {
        //                success = false,
        //                message = $"No record found with IdAgenda={idAgenda}"
        //            });
        //        }

        //        _logger.LogInformation("SoftDelete: Successfully deleted record with IdAgenda={Id}", idAgenda);

        //        return Ok(new
        //        {
        //            success = true,
        //            message = $"Record with IdAgenda={idAgenda} deleted successfully"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "SoftDelete: Failed to delete record with IdAgenda={Id}", idAgenda);
        //        return StatusCode(500, new
        //        {
        //            success = false,
        //            message = "Error occurred while deleting the record"
        //        });
        //    }
        //}
    }
}
