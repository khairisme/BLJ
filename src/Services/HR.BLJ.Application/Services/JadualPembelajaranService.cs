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
                _logger.LogError(ex, "GetTahunAsync: Failed to retrieve tahun data");
                throw;
            }
        }
    }
}
