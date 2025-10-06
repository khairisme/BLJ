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
        Task<List<AgendaPembelajaranResponseDto>> GetByIdJadualAsync(int idJadual);
        Task<int> CreateAsync(AgendaPembelajaranCreateRequestDto request);
        Task<AgendaPembelajaranResponseDto> GetByIdAsync(int idAgenda);
        Task<bool> SoftDeleteAsync(int idAgenda);

    }
}
