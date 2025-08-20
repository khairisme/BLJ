using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Interfaces
{
    public interface IAgendaPembelajaranService
    {
        Task<List<AgendaPembelajaranResponseDto>> GetAllAsync();
        Task<int> CreateAsync(AgendaPembelajaranCreateRequestDto request);

    }
}
