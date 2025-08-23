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
    public class RujPembelajaranService : IRujPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<RujPembelajaranService> _logger;
        public RujPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<RujPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }


        public async Task<List<RujPembelajaranResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("RujPembelajaranService.GetAllAsync: Called");

            try
            {
                var data = await _unitOfWork.Repository<RujPembelajaran>().GetAllAsync();

                var result = data.Select(x => new RujPembelajaranResponseDto
                {
                    Kod = x.Kod,
                    Nama = x.Nama,
                    Keterangan = x.Keterangan,
                }).ToList();

                _logger.LogInformation("RujPembelajaranService.GetAllAsync: Processed {Count} records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RujPembelajaranService.GetAllAsync: Failed to retrieve data");
                throw;
            }
        }


       

    }
}
