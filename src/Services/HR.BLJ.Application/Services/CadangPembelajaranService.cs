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
    public class CadangPembelajaranService : ICadangPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<CadangPembelajaranService> _logger;
        public CadangPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<CadangPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }

        #region Create Cadang Pembelajaran 
        /// <summary>
        /// Create a new Cadang Pembelajaran record
        /// </summary>
        /// <param name="request">The data required to create Cadang Pembelajaran</param>
        /// <returns>Created record details</returns>
        public async Task<int> CreateAsync(CadangPembelajaranCreateRequestDto request)
        {
            _logger.LogInformation("CreateAsync: Starting creation of new ProgramPembelajaran and CadangPembelajaran records");

            //Begin transaction
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Create ProgramPembelajaran entity from the request data
                var programPembelajaran = new ProgramPembelajaran
                {
                    KodRujProgramPembelajaran = request.KodRujProgramPembelajaran,
                    KodPembelajaran = request.KodPembelajaran,
                    NamaPembelajaran = request.NamaPembelajaran,
                    KodRujPengkelasanPembelajaran = request.KodRujPengkelasanPembelajaran,
                    KodRujKlusterProgramPembelajaran = request.KodRujKlusterProgramPembelajaran,
                    KodKategoriPembelajaran = request.KodKategoriPembelajaran,
                    KodSubKategoriPembelajaran = request.KodSubKategoriPembelajaran,
                    KodBidangPengkhususan = request.KodBidangPengkhususan,
                    KodSubBidangPengkhususan = request.KodSubBidangPengkhususan,
                    KodRujStrukturPembelajaran = request.KodRujStrukturPembelajaran,
                    Keterangan = request.Keterangan,
                    Objektif = request.Objektif
                };

                // Insert ProgramPembelajaran into the database
                await _unitOfWork.Repository<ProgramPembelajaran>().AddAsync(programPembelajaran);

                // Save changes to generate Id for ProgramPembelajaran
                await _unitOfWork.SaveChangesAsync();

                //  Create CadangPembelajaran entity, linking the generated IdProgramPembelajaran
                var cadangPembelajaran = new CadangPembelajaran
                {
                    IdProgramPembelajaran = programPembelajaran.Id,               // Link to newly created ProgramPembelajaran
                    IdPemilikKompetensi = request.IdPemilikKompetensi,           // Comes from request
                    SebabPerluSertai = request.SebabPerluSertai,                 // Comes from request
                   
                };

                // Insert CadangPembelajaran into the database
                await _unitOfWork.Repository<CadangPembelajaran>().AddAsync(cadangPembelajaran);

                // Save all changes
                await _unitOfWork.SaveChangesAsync();

                //  Commit the transaction
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("CreateAsync: Records created successfully. CadangPembelajaran Id = {Id}", cadangPembelajaran.Id);

                //  Return the Id of CadangPembelajaran (as per original method signature)
                return cadangPembelajaran.Id;
            }
            catch (Exception ex)
            {
                //  Rollback transaction on error
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CreateAsync: Failed to create records");
                throw;
            }
        }

        #endregion


    }
}
