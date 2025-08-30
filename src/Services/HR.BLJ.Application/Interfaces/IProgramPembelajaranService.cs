using HR.BLJ.Application.DTOs;
using HR.BLJ.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Interfaces
{
    public interface IProgramPembelajaranService
    {
        Task<List<string>> GetNamaAsync();

        Task<List<ExternalResponseDto>> GetRujPengkelasanPembelajaranAsync();

        Task<List<RujKategoriProgramPembelajaranResponseDto>> GetRujKategoriProgramPembelajaranAsync();
        Task<List<ExternalResponseDto>> GetRujSubKategoriProgramPembelajaranAsync(string kod);
        Task<List<BidangPengkhususanResponseDto>> GetBidangPengkhususanAsync();
        Task<List<ExternalResponseDto>> GetSubBidangPengkhususanAsync(string kod);
        Task<IEnumerable<UnitOrganisasResponseiDTO>> GetUnitOrganisasiAsync(string agensi);
        Task<List<ExternalResponseDto>> GetRujStatusAsync();
        Task<PagedResult<SenaraiRekodPembelajaranResponseDto>> SearchAsync(SenaraiRekodPembelajaranRequestDto search);
        Task<ProgramPembelajaranResponseDto> SearchByIdAsync(int Id);
        Task<bool> SoftDeleteAsync(int id);

    }
}
