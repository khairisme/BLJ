using HR.BLJ.Application.DTOs;
using HR.BLJ.Application.Interfaces;
using HR.BLJ.Core.Entities;
using HR.BLJ.Core.Interfaces;
using HR.BLJ.Infrastructure.Data.EntityFramework;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<List<JadualPembelajaranResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("GetAllAsync: Called in service");
            try
            {
                var data = await _unitOfWork.Repository<JadualPembelajaran>().GetAllAsync();

                _logger.LogInformation("GetAllAsync: Retrieved {Count} records from database", data.Count());
                var result = data.Select(x => new JadualPembelajaranResponseDto 
                { 
                    Id = x.Id,
                    IdProgramPembelajaran=x.IdProgramPembelajaran,
                    IdRekodPembelajaran=x.IdRekodPembelajaran,
                    TarikhBukaPermohonan=x.TarikhBukaPermohonan,
                    TarikhTutupPermohonan=x.TarikhTutupPermohonan,
                    TarikhMulaPembelajaran=x.TarikhMulaPembelajaran,
                    TarikhTamatPembelajaran=x.TarikhTamatPembelajaran,
                    JumlahJam=x.JumlahJam,
                    LokasiProgram=x.LokasiProgram
                }
                )
                    .ToList();
                _logger.LogInformation("GetAllAsync: Successfully processed {Count} JadualPembelajaran records", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllAsync: Failed to retrieve  data");
                throw;
            }
        }

        public async Task<int> CreateAsync(JadualPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("CreateAsync: Creating new JadualPembelajaran record");
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var entity = new JadualPembelajaran
                {
                    IdProgramPembelajaran = request.IdProgramPembelajaran,
                    IdRekodPembelajaran = request.IdRekodPembelajaran,
                    TarikhBukaPermohonan = request.TarikhBukaPermohonan,
                    TarikhTutupPermohonan = request.TarikhTutupPermohonan,
                    TarikhMulaPembelajaran = request.TarikhMulaPembelajaran,
                    TarikhTamatPembelajaran = request.TarikhTamatPembelajaran,
                    JumlahJam = request.JumlahJam,
                    LokasiProgram = request.LokasiProgram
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
    }
}
