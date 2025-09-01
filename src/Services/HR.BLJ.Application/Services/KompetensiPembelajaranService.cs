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
    public class KompetensiPembelajaranService : IKompetensiPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<KompetensiPembelajaranService> _logger;
        public KompetensiPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<KompetensiPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }
        

        public async Task<List<KompetensiPembelajaranResponseDto>> GetByProgramPembelajaranIdAsync(int idProgramPembelajaran)
        {
            _logger.LogInformation("GetByProgramPembelajaranIdAsync: Called for IdProgramPembelajaran={Id}", idProgramPembelajaran);

            try
            {
                var data = await _dbContext.KompetensiPembelajaran
                .Where(k => k.IdProgramPembelajaran == idProgramPembelajaran)
                .Select(k => new
                {
                    k.Id,
                    k.KodRujKompetensi,
                    k.NamaKompetensi,
                    k.KodRujSkalaKompetensi
                })
                .ToListAsync();

                var result= data.Select((x, index) => new KompetensiPembelajaranResponseDto
                {
                    Bil = index + 1, // runtime serial number
                    Id = x.Id,
                    KodRujKompetensi = x.KodRujKompetensi,
                    NamaKompetensi = x.NamaKompetensi,
                    KodRujSkalaKompetensi = x.KodRujSkalaKompetensi
                }).ToList();

                _logger.LogInformation("GetByProgramPembelajaranIdAsync: Retrieved {Count} records from database", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByProgramPembelajaranIdAsync: Failed for IdProgramPembelajaran={Id}", idProgramPembelajaran);
                throw;
            }
        }

        

        public async Task<KompetensiPembelajaranResponseDto> GetByIdAsync(int idKompetensi)
        {
            _logger.LogInformation("GetByIdAsync: Called for IdKompetensi={Id}", idKompetensi);

            try
            {
                var result = await _dbContext.KompetensiPembelajaran
                    .Where(x => x.Id == idKompetensi)
                    .Select(x => new KompetensiPembelajaranResponseDto
                    {
                        Id = x.Id,
                        KodRujKompetensi = x.KodRujKompetensi,
                        NamaKompetensi = x.NamaKompetensi,
                        KodRujSkalaKompetensi = x.KodRujSkalaKompetensi
                    })
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogWarning("GetByIdAsync: No record found for IdKompetensi={Id}", idKompetensi);
                }
                else
                {
                    result.Bil = 1;
                    _logger.LogInformation("GetByIdAsync: Successfully retrieved record for IdKompetensi={Id}", idKompetensi);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByIdAsync: Failed for IdKompetensi={Id}", idKompetensi);
                throw;
            }
        }

        


        public async Task<bool> SoftDeleteAsync(int idKompetensi)
        {
            try
            {
                _logger.LogInformation("SoftDeleteAsync: Attempting to delete record with IdKompetensi={IdKompetensi}", idKompetensi);
                var entity = await _dbContext.KompetensiPembelajaran
                    .FirstOrDefaultAsync(x => x.Id == idKompetensi);

                if (entity == null)
                {
                    _logger.LogWarning("SoftDeleteAsync: No record found for IdKompetensi={IdKompetensi}", idKompetensi);
                    return false;
                }

                entity.StatusAktif = false;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("SoftDeleteAsync: Successfully deleted record with IdKompetensi={IdKompetensi}", idKompetensi);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDeleteAsync: Error occurred while deleting record with IdKompetensi={IdKompetensi}", idKompetensi);
                throw;
            }
        }



    }
}
