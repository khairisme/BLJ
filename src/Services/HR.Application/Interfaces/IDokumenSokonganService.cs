using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Interfaces
{
    public interface IDokumenSokonganService
    {

        Task<List<DokumenSokonganResponseDto>> GetByRekodPembelajaranIdAsync(int idRekodPembelajaran);
        Task<DokumenSokonganResponseDto> GetByIdAsync(int idDokumen);
        Task<bool> SoftDeleteAsync(int idDokumen);
        Task<long> UploadDokumenAsync(DokumenSokonganRequestDto request);

        Task<List<ExternalResponseDto>> GetRujkategoridokumenAsync();

    }
}
