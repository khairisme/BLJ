using HR.BLJ.Application.DTOs;
using HR.BLJ.Application.Interfaces;
using HR.BLJ.Core.Entities;
using HR.BLJ.Core.Interfaces;
using HR.BLJ.Infrastructure.Data.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Services
{
    public class AgendaPembelajaranService : IAgendaPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<AgendaPembelajaranService> _logger;
        public AgendaPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<AgendaPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }


        public async Task<List<AgendaPembelajaranResponseDto>> GetByIdJadualAsync(int idJadual)
        {
            _logger.LogInformation("AgendaPembelajaranService.GetByIdJadualAsync: Called for IdJadual={Id}", idJadual);

            try
            {
                var data = await _dbContext.AgendaPembelajaran
                    .Where(x => x.IdJadualPembelajaran == idJadual && x.StatusAktif)
                    .Select(x => new AgendaPembelajaranResponseDto
                    {
                        Id = x.Id,
                        IdJadualPembelajaran = x.IdJadualPembelajaran,
                        Hari = x.Hari,
                        Sesi = x.Sesi,
                        MasaMula = x.MasaMula,
                        MasaTamat = x.MasaTamat,
                        Jam = x.Jam,
                        AktivitiYangDilakukan = x.AktivitiYangDilakukan
                    })
                    .ToListAsync();

                var result = data
                    .Select((item, index) =>
                    {
                        item.Bil = index + 1; 
                        return item;
                    })
                    .ToList();

                _logger.LogInformation(
                    "AgendaPembelajaranService.GetByIdJadualAsync: Retrieved {Count} records for IdJadual={Id}",
                    result.Count, idJadual);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AgendaPembelajaranService.GetByIdJadualAsync: Failed for IdJadual={Id}", idJadual);
                throw;
            }
        }



        public async Task<int> CreateAsync(AgendaPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("CreateAsync: Creating new AgendaPembelajaran record");
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = new AgendaPembelajaran
                {
                    IdJadualPembelajaran = request.IdJadualPembelajaran,
                    Hari = request.Hari,
                    Sesi = request.Sesi,
                    MasaMula = request.MasaMula,
                    MasaTamat = request.MasaTamat,
                    Jam = request.Jam,
                    AktivitiYangDilakukan = request.AktivitiYangDilakukan,
                    IdCipta = Guid.NewGuid(),
                    TarikhCipta = DateTime.UtcNow,
                    StatusAktif=true
                    
                };

                await _unitOfWork.Repository<AgendaPembelajaran>().AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("CreateAsync: AgendaPembelajaran created successfully with Id {Id}", entity.Id);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CreateAsync: Failed to create AgendaPembelajaran record");
                throw;
            }
        }

        public async Task<AgendaPembelajaranResponseDto> GetByIdAsync(int idAgenda)
        {
            _logger.LogInformation("GetByIdAsync: Called for IdAgenda={Id}", idAgenda);

            try
            {
                var result = await _dbContext.AgendaPembelajaran
                    .Where(x => x.Id == idAgenda)
                    .Select(x => new AgendaPembelajaranResponseDto
                    {
                        Id = x.Id,
                        IdJadualPembelajaran = x.IdJadualPembelajaran,
                        Hari = x.Hari,
                        Sesi = x.Sesi,
                        MasaMula = x.MasaMula,
                        MasaTamat = x.MasaTamat,
                        Jam = x.Jam,
                        AktivitiYangDilakukan = x.AktivitiYangDilakukan,
                        StatusAktif=x.StatusAktif
                    })
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogWarning("GetByIdAsync: No record found for IdAgenda={Id}", idAgenda);
                }
                else
                {
                    result.Bil = 1;
                    _logger.LogInformation("GetByIdAsync: Successfully retrieved record for IdAgenda={Id}", idAgenda);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByIdAsync: Failed for IdAgenda={Id}", idAgenda);
                throw;
            }
        }


        public async Task<bool> SoftDeleteAsync(int idAgenda)
        {
            try
            {
                _logger.LogInformation("SoftDeleteAsync: Attempting to delete record with IdAgenda={Id}", idAgenda);

                var entity = await _dbContext.AgendaPembelajaran
                    .FirstOrDefaultAsync(x => x.Id == idAgenda);

                if (entity == null)
                {
                    _logger.LogWarning("SoftDeleteAsync: No record found for IdAgenda={Id}", idAgenda);
                    return false;
                }

                entity.StatusAktif = false;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("SoftDeleteAsync: Successfully deleted record with IdAgenda={Id}", idAgenda);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDeleteAsync: Error occurred while deleting record with IdAgenda={Id}", idAgenda);
                throw;
            }
        }


    }
}
