using HR.BLJ.Application.DTOs;
using HR.BLJ.Application.Interfaces;
using HR.BLJ.Core.Entities;
using HR.BLJ.Core.Interfaces;
using HR.BLJ.Infrastructure.Data.EntityFramework;
using HR.BLJ.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HR.BLJ.Application.Services
{
    public class DokumenSokonganService : IDokumenSokonganService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<DokumenSokonganService> _logger;
        private readonly IFileUploadService _fileUploadService;
        public DokumenSokonganService(IUnitOfWork unitOfWork, HRDbContext dbContext, IFileUploadService fileUploadService, ILogger<DokumenSokonganService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _fileUploadService = fileUploadService;
            _logger = logger;
        }
        

        public async Task<List<DokumenSokonganResponseDto>> GetByRekodPembelajaranIdAsync(int idRekodPembelajaran)
        {
            _logger.LogInformation("GetByRekodPembelajaranIdAsync: Called for IdRekodPembelajaran={Id}", idRekodPembelajaran);

            try
            {
                var data = await _dbContext.DokumenSokongan
                .Where(k => k.IdRekodPembelajaran == idRekodPembelajaran)
                .Select(k => new
                {
                    k.Id,
                    k.NamaDokumen,
                    k.KodRujKategoriDokumenSokongan,
                    k.PautanFail
                })
                .ToListAsync();

                var result= data.Select((x, index) => new DokumenSokonganResponseDto
                {
                    Bil = index + 1, // runtime serial number
                    Id = x.Id,
                    NamaDokumen = x.NamaDokumen,
                    JenisDokumen = x.KodRujKategoriDokumenSokongan,
                    Pautan = x.PautanFail
                }).ToList();

                _logger.LogInformation("GetByRekodPembelajaranIdAsync: Retrieved {Count} records from database", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByRekodPembelajaranIdAsync: Failed for IdRekodPembelajaran={Id}", idRekodPembelajaran);
                throw;
            }
        }

        

        public async Task<DokumenSokonganResponseDto> GetByIdAsync(int idDokumen)
        {
            _logger.LogInformation("GetByIdAsync: Called for IdDokumen={Id}", idDokumen);

            try
            {
                var result = await _dbContext.DokumenSokongan
                    .Where(x => x.Id == idDokumen)
                    .Select(x => new DokumenSokonganResponseDto
                    {
                        Id = x.Id,
                        NamaDokumen = x.NamaDokumen,
                        JenisDokumen = x.KodRujKategoriDokumenSokongan,
                        Pautan = x.PautanFail
                    })
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogWarning("GetByIdAsync: No record found for IdDokumen={Id}", idDokumen);
                }
                else
                {
                    result.Bil = 1;
                    _logger.LogInformation("GetByIdAsync: Successfully retrieved record for IdDokumen={Id}", idDokumen);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetByIdAsync: Failed for IdDokumen={Id}", idDokumen);
                throw;
            }
        }

        


        public async Task<bool> SoftDeleteAsync(int idDokumen)
        {
            try
            {
                _logger.LogInformation("SoftDeleteAsync: Attempting to delete record with IdDokumen={Id}", idDokumen);
                var entity = await _dbContext.DokumenSokongan
                    .FirstOrDefaultAsync(x => x.Id == idDokumen);

                if (entity == null)
                {
                    _logger.LogWarning("SoftDeleteAsync: No record found for IdDokumen={Id}", idDokumen);
                    return false;
                }

                entity.StatusAktif = false;

                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("SoftDeleteAsync: Successfully deleted record with IdDokumen={Id}", idDokumen);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDeleteAsync: Error occurred while deleting record with IdDokumen={Id}", idDokumen);
                throw;
            }
        }


        public async Task<long> UploadDokumenAsync(DokumenSokonganRequestDto request)
        {
            _logger.LogInformation("CreateAsync: Creating new DokumenSokongan record");
            var userId = Guid.NewGuid();
            // Save file
            var relativePath = await _fileUploadService.SaveFileAsync(request.File, userId);
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Create entity
                var entity = new DokumenSokongan
                {
                    IdRekodPembelajaran = request.IdRekodPembelajaran,
                    KodRujKategoriDokumenSokongan = request.KodRujKategoriDokumenSokongan,
                    NamaDokumen = request.File.FileName,
                    FormatDokumen = Path.GetExtension(request.File.FileName),
                    SaizDokumen = (request.File.Length / 1024).ToString() + " KB",
                    PautanFail = relativePath,
                    StatusAktif = true,
                    IdCipta = userId,
                    TarikhCipta = DateTime.UtcNow
                };

                _dbContext.DokumenSokongan.Add(entity);
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("CreateAsync: DokumenSokongan created successfully with Id {Id}", entity.Id);
                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CreateAsync: Failed to create DokumenSokongan record");
                throw;
            }
        }



    }
}
