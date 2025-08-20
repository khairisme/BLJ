using HR.BLJ.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Interfaces
{
    public interface IJadualPembelajaranService
    {
        Task<List<int>> GetTahunAsync();
        Task<List<JadualPembelajaranResponseDto>> GetAllAsync();
        

    }
}
