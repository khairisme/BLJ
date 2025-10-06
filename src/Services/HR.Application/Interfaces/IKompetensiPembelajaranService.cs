using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Interfaces
{
    public interface IKompetensiPembelajaranService
    {
        
        Task<List<KompetensiPembelajaranResponseDto>> GetByProgramPembelajaranIdAsync(int idProgramPembelajaran);
        Task<KompetensiPembelajaranResponseDto> GetByIdAsync(int idKompetensi);
        Task<bool> SoftDeleteAsync(int idKompetensi);
        Task<int> CreateAsync(KompetensiPembelajaranRequestDto request);

        Task<List<ExternalPDPResponseDto>> GetRujJenisKompetensiAsync();
        Task<List<ExternalPDPResponseDto>> GetKompetensiAsync();
        Task<List<ExternalPDPResponseDto>> GetRujSkalaKompetensiAsync();

    }
}
