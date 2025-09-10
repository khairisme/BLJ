using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class ProgramPembelajaranResponseDto
    {
        public int Id { get; set; }
        public string KodProgramPembelajaran { get; set; }
        public string KodRujPembelajaran { get; set; }
        public string NamaPembelajaran { get; set; }
       // public string Siri { get; set; }
        public string KodRujPengkelasanPembelajaran { get; set; }
        public string KodKategoriPembelajaran { get; set; }
        public string KodSubKategoriPembelajaran { get; set; }
        public int IdJenisPembelajaran { get; set; }
        public string? Keterangan { get; set; }
        public string? Objektif { get; set; }
        public int? IdAgensiPenganjur { get; set; }
        public string? NamaLainLainAgensi { get; set; }
        public int? IdPengendaliPembelajaran { get; set; }
        public string? NamaLainLainPengendali { get; set; }
        public string? KodBidangPengkhususan { get; set; }
        public string? KodSubBidangPengkhususan { get; set; }
        //public int? IdKompetensiPembelajaran { get; set; }
        //public int? IdSasaranPembelajaran { get; set; }

    }

    public class SenaraiRekodPembelajaranRequestDto
    {
        public string? Program { get; set; }
        public int? Tahun { get; set; }
        public int? Agensi { get; set; }
        public string? Pengkelasan { get; set; }
        public string? Kategori { get; set; }
        public string? Jenis { get; set; }
        public string? Status { get; set; }
        public string? Kod { get; set; }
        public string? Nama { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;   // default first page
        public int PageSize { get; set; } = 10;    // default 10 per page
    }

    public class PagedResult<T>
    {
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public List<T> Items { get; set; } = new List<T>();
    }
    public class SenaraiRekodPembelajaranResponseDto
    {
        public int Bil { get; set; }
        public int Id { get; set; }
        public int Tahun { get; set; }
        public string AgensiPenganjur { get; set; }
        public string PengkelasanPembelajaran { get; set; }
        public string KategoriPembelajaran { get; set; }
        public string JenisKlusterPembelajaran { get; set; }
        public string NamaPembelajaran { get; set; }
        public DateTime TarikhMula { get; set; }
        public DateTime TarikhTamat { get; set; }
        public int JumlahJam { get; set; }
        public string StatusRekod { get; set; }
    }


    public class ProgramPembelajaranCreateDto
    {
        [Required, StringLength(2)]
        public string KodRujProgramPembelajaran { get; set; }

        [Required, StringLength(50)]
        public string KodPembelajaran { get; set; }

        [Required, StringLength(150)]
        public string NamaPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodRujPengkelasanPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodRujKlusterProgramPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodKategoriPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodSubKategoriPembelajaran { get; set; }

        [Required, StringLength(10)]
        public string KodBidangPengkhususan { get; set; }

        [Required, StringLength(10)]
        public string KodSubBidangPengkhususan { get; set; }

        [Required, StringLength(2)]
        public string KodRujStrukturPembelajaran { get; set; }

        [StringLength(200)]
        public string? Keterangan { get; set; }

        public string? Objektif { get; set; }

        [Required]
        public int IdAgensiPenganjur { get; set; }

        [StringLength(150)]
        public string? NamaLainLainAgensi { get; set; }

        public int? IdPengendaliPembelajaran { get; set; }

        [StringLength(150)]
        public string? NamaLainLainPengendali { get; set; }

        
       
    }

    public class UpdateAgensiPenganjurDto
    {
        [Required]
        public int IdProgramPembelajaran { get; set; }
        [Required]
        public int IdAgensiPenganjur { get; set; }

        [StringLength(150)]
        public string? NamaLainLainAgensi { get; set; }

       
    }

    public class UpdatePengendaliDto
    {
        [Required]
        public int IdProgramPembelajaran { get; set; }
        [Required]
        public int IdPengendaliPembelajaran { get; set; }
        [StringLength(150)]
        public string? NamaLainLainPengendali { get; set; }

       
    }
}
