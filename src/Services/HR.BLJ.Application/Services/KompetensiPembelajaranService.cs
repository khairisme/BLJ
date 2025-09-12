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

        /// <summary>
        /// Get list of KompetensiPembelajaran by ProgramPembelajaran Id
        /// </summary>
        /// <param name="idProgramPembelajaran"></param>
        /// <returns>List<KompetensiPembelajaranResponseDto></returns>
        public async Task<List<KompetensiPembelajaranResponseDto>> GetByProgramPembelajaranIdAsync(int idProgramPembelajaran)
        {
            _logger.LogInformation("GetByProgramPembelajaranIdAsync: Called for IdProgramPembelajaran={Id}", idProgramPembelajaran);

            try
            {
                // Step 1: Fetch from DB
                var data = await _dbContext.KompetensiPembelajaran
                    .Where(k => k.IdProgramPembelajaran == idProgramPembelajaran)
                    .Select(k => new
                    {
                        k.Id,
                        k.IdProgramPembelajaran,
                        k.IdRujJenisKompetensi,
                        k.IdKompetensi,
                        k.IdRujSkalaKompetensi
                    })
                    .ToListAsync();

                // Step 2: Load external/static data once
                var jenisList = await GetRujJenisKompetensiAsync();
                var kompetensiList = await GetKompetensiAsync();
                var skalaList = await GetRujSkalaKompetensiAsync();

                // Step 3: Merge DB with static names
                var result = data.Select((x, index) => new KompetensiPembelajaranResponseDto
                {
                    Bil = index + 1, // runtime serial number
                    Id = x.Id,
                    IdProgramPembelajaran = x.IdProgramPembelajaran,
                    IdRujJenisKompetensi = x.IdRujJenisKompetensi,
                    IdKompetensi = x.IdKompetensi,
                    IdRujSkalaKompetensi = x.IdRujSkalaKompetensi,

                    // lookup names
                    KodRujKompetensi = jenisList.FirstOrDefault(j => j.Id == x.IdRujJenisKompetensi)?.Nama,
                    NamaKompetensi = kompetensiList.FirstOrDefault(k => k.Id == x.IdKompetensi)?.Nama,
                    KodRujSkalaKompetensi = skalaList.FirstOrDefault(s => s.Id == x.IdRujSkalaKompetensi)?.Nama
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
        /// <summary>
        /// Get KompetensiPembelajaran by its Id
        /// </summary>
        /// <param name="idKompetensi"></param>
        /// <returns>KompetensiPembelajaranResponseDto</returns>
        public async Task<KompetensiPembelajaranResponseDto> GetByIdAsync(int idKompetensi)
        {
            // Step 1: Get DB record
            var dbData = await _dbContext.KompetensiPembelajaran
                .Where(x => x.Id == idKompetensi)
                .Select(x => new
                {
                    x.Id,
                    x.IdProgramPembelajaran,
                    x.IdRujJenisKompetensi,
                    x.IdKompetensi,
                    x.IdRujSkalaKompetensi
                })
                .FirstOrDefaultAsync();

            if (dbData == null) return null;

            // Step 2: Load external/static data
            var jenisList = await GetRujJenisKompetensiAsync();
            var kompetensiList = await GetKompetensiAsync();
            var skalaList = await GetRujSkalaKompetensiAsync();

            // Step 3: Enrich with static names
            var response = new KompetensiPembelajaranResponseDto
            {
                Id = dbData.Id,
                IdProgramPembelajaran = dbData.IdProgramPembelajaran,
                IdRujJenisKompetensi = dbData.IdRujJenisKompetensi,
                IdKompetensi = dbData.IdKompetensi,
                IdRujSkalaKompetensi = dbData.IdRujSkalaKompetensi,

                KodRujKompetensi = jenisList.FirstOrDefault(j => j.Id == dbData.IdRujJenisKompetensi)?.Nama,
                NamaKompetensi = kompetensiList.FirstOrDefault(k => k.Id == dbData.IdKompetensi)?.Nama,
                KodRujSkalaKompetensi = skalaList.FirstOrDefault(s => s.Id == dbData.IdRujSkalaKompetensi)?.Nama
            };

            return response;
        }
        /// <summary>
        /// Soft delete KompetensiPembelajaran by setting StatusAktif to false
        /// </summary>
        /// <param name="idKompetensi"></param>
        /// <returns>bool</returns>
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
        /// <summary>
        /// Create new KompetensiPembelajaran record
        /// </summary>
        /// <param name="request"></param>
        /// <returns>int</returns>
        public async Task<int> CreateAsync(KompetensiPembelajaranRequestDto request)
        {
            _logger.LogInformation("CreateAsync: Creating new KompetensiPembelajaran record");
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = new KompetensiPembelajaran
                {
                    IdProgramPembelajaran = request.IdProgramPembelajaran,
                    IdRujJenisKompetensi = request.IdRujJenisKompetensi,
                    IdKompetensi = request.IdKompetensi,
                    IdRujSkalaKompetensi = request.IdRujSkalaKompetensi,
                    //KodRujStatus = request.KodRujStatus,
                   // IdCipta = Guid.NewGuid(),
                    //TarikhCipta = DateTime.UtcNow
                };

                await _unitOfWork.Repository<KompetensiPembelajaran>().AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("CreateAsync: KompetensiPembelajaran created successfully with Id {Id}", entity.Id);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CreateAsync: Failed to create KompetensiPembelajaran record");
                throw;
            }
        }

        #region   External Module

        /// <summary>
        /// Fetches RujJenisKompetensi data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalPDPResponseDto>> GetRujJenisKompetensiAsync()
        {

            _logger.LogInformation("GetRujJenisKompetensiAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalPDPResponseDto>
                {
                    new ExternalPDPResponseDto { Id = 1, Nama = "Generik" },
                    new ExternalPDPResponseDto { Id = 2, Nama = "Fungsian" }
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetRujJenisKompetensiAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetRujJenisKompetensiAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion


        #region   External Module

        /// <summary>
        /// Fetches Kompetensi data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalPDPResponseDto>> GetKompetensiAsync()
        {

            _logger.LogInformation("GetKompetensiAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalPDPResponseDto>
                {
                    new ExternalPDPResponseDto { Id = 1, Nama = "string" },
                    new ExternalPDPResponseDto { Id = 2, Nama = "Literasi Digital" },
                    new ExternalPDPResponseDto { Id = 3, Nama = "Kemahiran Bahasa " }
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetKompetensiAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetKompetensiAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion


        #region   External Module

        /// <summary>
        /// Fetches RujSkalaKompetensi data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalPDPResponseDto>> GetRujSkalaKompetensiAsync()
        {

            _logger.LogInformation("GetRujSkalaKompetensiAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalPDPResponseDto>
                {
                    new ExternalPDPResponseDto { Id = 1, Nama = "TERHAD" },
                    new ExternalPDPResponseDto { Id = 2, Nama = "ASAS" },
                    new ExternalPDPResponseDto { Id = 3, Nama = "CEKAP" },
                    new ExternalPDPResponseDto { Id = 3, Nama = "EFEKTIF" },
                    new ExternalPDPResponseDto { Id = 3, Nama = "PAKAR" }
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetRujSkalaKompetensiAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetRujSkalaKompetensiAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion
    }
}
