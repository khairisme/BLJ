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
    public class ProgramPembelajaranService : IProgramPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<ProgramPembelajaranService> _logger;
        public ProgramPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<ProgramPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }
        public async Task<List<string>> GetNamaAsync()
        {
            _logger.LogInformation("GetNamaAsync: Called in service");

            try
            {
                var data = await _unitOfWork.Repository<ProgramPembelajaran>().GetAllAsync();

                _logger.LogInformation("GetNamaAsync: Retrieved {Count} records from database", data.Count());

                var result = data
                    .Select(x => x.NamaPembelajaran)
                    .Distinct()
                    .OrderBy(y => y)
                    .ToList();

                _logger.LogInformation("GetNamaAsync: Successfully processed {Count} nama records", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetNamaAsync: Failed to retrieve data");
                throw;
            }
        }


    }
}
