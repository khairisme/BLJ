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
        Task<List<ExternalResponseDto>> GetRujProgramPembelajaran();
        Task<List<ExternalResponseDto>> GetPengkelasanPembelajaranAsync();
        Task<List<ExternalResponseDto>> GetJenisPembelajaranAsync();
        Task<List<RujKategoriProgramPembelajaranResponseDto>> GetKategoriPembelajaranAsync();
        Task<List<ExternalResponseDto>> GetSubKategoriPembelajaranAsync(string kodKategoriProgramPembelajaranInduk);
        Task<List<BidangPengkhususanResponseDto>> GetBidangPengkhususanAsync();
        Task<List<ExternalResponseDto>> GetSubBidangPengkhususanAsync(string kodInduk);
        Task<List<ExternalResponseDto>> GetStrukturPembelajaranAsync();
        Task<IEnumerable<UnitOrganisasResponseiDTO>> GetUnitOrganisasiAsync();
        Task<List<ExternalResponseDto>> GetRujStatusAsync();
        Task<PagedResult<SenaraiRekodPembelajaranResponseDto>> SearchAsync(SenaraiRekodPembelajaranRequestDto search);
        Task<ProgramPembelajaranResponseDto> GetByIdAsync(int Id);
        Task<bool> SoftDeleteAsync(int id);
       

        Task<int> CreateAsync(ProgramPembelajaranCreateDto request);
        Task<int> UpdateAgensiPenganjurAsync(UpdateAgensiPenganjurDto request);
        Task<int> UpdatePengendaliAsync(UpdatePengendaliDto request);

        Task<int> CheckDuplicateKodPembelajaranAsync(string kodPembelajaran);

        Task<List<string>> GetKodPembelajaranAsync();

    }
}
