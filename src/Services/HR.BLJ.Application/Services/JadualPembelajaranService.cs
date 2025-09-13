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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HR.BLJ.Application.Services
{
    public class JadualPembelajaranService : IJadualPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<JadualPembelajaranService> _logger;
        public JadualPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<JadualPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }

        #region GetTahun(Tahun dropdown for search screen)
        /// <summary>
        /// Get distinct years from TarikhMulaPembelajaran in JadualPembelajaran
        /// </summary>
        /// <returns>List<int></returns>
        public async Task<List<int>> GetTahunAsync()
        {
            _logger.LogInformation("GetTahunAsync: Called in service");
            try
            {
                var data = await _unitOfWork.Repository<JadualPembelajaran>().GetAllAsync();

                _logger.LogInformation("GetTahunAsync: Retrieved {Count} records from database", data.Count());

                var result = data
            .Select(x => x.TarikhMulaPembelajaran.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

                _logger.LogInformation("GetTahunAsync: Successfully processed {Count} tahun records", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTahunAsync: Failed to retrieve  data");
                throw;
            }
        }

        #endregion

        /// <summary>
        /// Get list of JadualPembelajaran by ProgramPembelajaran Id
        /// </summary>
        /// <param name="idProgramPembelajaran"></param>
        /// <returns>List<JadualPembelajaranResponseDto></returns>
        public async Task<List<JadualPembelajaranResponseDto>> GetByProgramPembelajaranIdAsync(int idProgramPembelajaran)
        {
            _logger.LogInformation("GetByProgramPembelajaranIdAsync: Called for IdProgramPembelajaran={Id}", idProgramPembelajaran);

            try
            {
                var data = await _dbContext.JadualPembelajaran
                    .Where(x => x.IdProgramPembelajaran == idProgramPembelajaran)
                    .Select(x => new JadualPembelajaranResponseDto
                    {
                        Id = x.Id,
                        IdProgramPembelajaran = x.IdProgramPembelajaran,
                        Siri=x.Siri,
                        TarikhMulaPembelajaran = x.TarikhMulaPembelajaran,
                        MasaMulaPembelajaran = x.MasaMulaPembelajaran,
                        TarikhTamatPembelajaran = x.TarikhTamatPembelajaran,
                        MasaTamatPembelajaran = x.MasaTamatPembelajaran,
                        JumlahJam = x.JumlahJam,
                        LokasiProgram = x.LokasiProgram
                    })
                    .ToListAsync();
                var result = data
           .Select((item, index) =>
           {
               item.Bil = index + 1;
               return item;
           })
           .ToList();

                _logger.LogInformation("GetByProgramPembelajaranIdAsync: Retrieved {Count} records from database", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByProgramPembelajaranIdAsync: Failed for IdProgramPembelajaran={Id}", idProgramPembelajaran);
                throw;
            }

        }

        /// <summary>
        /// Create new JadualPembelajaran record
        /// </summary>
        /// <param name="request"></param>
        /// <returns>int</returns>
        public async Task<int> CreateAsync(JadualPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("CreateAsync: Creating new JadualPembelajaran record");
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = new JadualPembelajaran
                {
                    IdProgramPembelajaran = request.IdProgramPembelajaran,
                    Siri = request.Siri,
                    TarikhMulaPembelajaran = request.TarikhMulaPembelajaran,
                    MasaMulaPembelajaran = request.MasaMulaPembelajaran,
                    TarikhTamatPembelajaran = request.TarikhTamatPembelajaran,
                    MasaTamatPembelajaran = request.MasaTamatPembelajaran,
                    JumlahJam = request.JumlahJam,
                    LokasiProgram = request.LokasiProgram,
                    //KodRujStatus = request.KodRujStatus,
                   // IdCipta = Guid.NewGuid(),
                   //TarikhCipta = DateTime.UtcNow
                };

                await _unitOfWork.Repository<JadualPembelajaran>().AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("CreateAsync: JadualPembelajaran created successfully with Id {Id}", entity.Id);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CreateAsync: Failed to create JadualPembelajaran record");
                throw;
            }
            
        }
        /// <summary>
        /// Get JadualPembelajaran by Id
        /// </summary>
        /// <param name="idJadual"></param>
        /// <returns>JadualPembelajaranResponseDto</returns>
        public async Task<JadualPembelajaranResponseDto> GetByIdAsync(int idJadual)
        {
            _logger.LogInformation("GetByIdAsync: Called for IdJadual={Id}", idJadual);

            try
            {
                var result = await _dbContext.JadualPembelajaran
                    .Where(x => x.Id == idJadual)
                    .Select(x => new JadualPembelajaranResponseDto
                    {
                        Id = x.Id,
                        IdProgramPembelajaran = x.IdProgramPembelajaran,
                        Siri = x.Siri,
                        TarikhMulaPembelajaran = x.TarikhMulaPembelajaran,
                        MasaMulaPembelajaran = x.MasaMulaPembelajaran,
                        TarikhTamatPembelajaran = x.TarikhTamatPembelajaran,
                        MasaTamatPembelajaran = x.MasaTamatPembelajaran,
                        JumlahJam = x.JumlahJam,
                        LokasiProgram = x.LokasiProgram
                    })
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogWarning("GetByIdAsync: No record found for IdJadual={Id}", idJadual);
                }
                else
                {
                    result.Bil = 1;
                    _logger.LogInformation("GetByIdAsync: Successfully retrieved record for IdJadual={Id}", idJadual);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByIdAsync: Failed for IdJadual={Id}", idJadual);
                throw;
            }
            
        }
        /// <summary>
        /// Hard delete JadualPembelajaran by Id
        /// </summary>
        /// <param name="idJadual"></param>
        /// <returns>bool</returns>
        public async Task<bool> HardDeleteAsync(int idJadual)
        {
            try
            {
                _logger.LogInformation("HardDeleteAsync: Attempting to delete record with IdJadual={Id}", idJadual);
                var entity = await _dbContext.JadualPembelajaran
                    .FirstOrDefaultAsync(x => x.Id == idJadual);

                if (entity == null)
                {
                    _logger.LogWarning("HardDeleteAsync: No record found for IdJadual={Id}", idJadual);
                    return false;
                }

                _dbContext.JadualPembelajaran.Remove(entity);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("HardDeleteAsync: Successfully deleted record with IdJadual={Id}", idJadual);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HardDeleteAsync: Error occurred while deleting record with IdJadual={Id}", idJadual);
                throw; 
            }
        }

        /// <summary>
        /// Soft delete JadualPembelajaran by setting StatusAktif to false
        /// </summary>
        /// <param name="idJadual"></param>
        /// <returns>bool</returns>
        public async Task<bool> SoftDeleteAsync(int idJadual)
        {
            try
            {
                _logger.LogInformation("SoftDeleteAsync: Attempting to delete record with IdJadual={Id}", idJadual);
                var entity = await _dbContext.JadualPembelajaran
                    .FirstOrDefaultAsync(x => x.Id == idJadual);

                if (entity == null)
                {
                    _logger.LogWarning("SoftDeleteAsync: No record found for IdJadual={Id}", idJadual);
                    return false;
                }

                entity.StatusAktif = false;
                
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("SoftDeleteAsync: Successfully deleted record with IdJadual={Id}", idJadual);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDeleteAsync: Error occurred while deleting record with IdJadual={Id}", idJadual);
                throw;
            }
        }

    }
}
