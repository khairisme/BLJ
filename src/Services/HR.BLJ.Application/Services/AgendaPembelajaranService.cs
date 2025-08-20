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


        public async Task<List<AgendaPembelajaranResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("AgendaPembelajaranService.GetAllAsync: Called");

            try
            {
                var data = await _unitOfWork.Repository<AgendaPembelajaran>().GetAllAsync();

                var result = data.Select(x => new AgendaPembelajaranResponseDto
                {
                    Id = x.Id,
                    IdJadualPembelajaran = x.IdJadualPembelajaran,
                    Hari = x.Hari,
                    Sesi = x.Sesi,
                    MasaMula = x.MasaMula,
                    MasaTamat = x.MasaTamat,
                    Jam = x.Jam,
                    AktivitiYangDilakukan = x.AktivitiYangDilakukan
                }).ToList();

                _logger.LogInformation("AgendaPembelajaranService.GetAllAsync: Processed {Count} records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AgendaPembelajaranService.GetAllAsync: Failed to retrieve data");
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
                    TarikhCipta = DateTime.UtcNow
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

    }
}
