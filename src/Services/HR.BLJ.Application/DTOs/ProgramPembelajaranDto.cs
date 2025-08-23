using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class ProgramPembelajaranResponseDto
    {
        public string KodProgramPembelajaran { get; set; }
        public string KodRujPembelajaran { get; set; }
        public string NamaPembelajaran { get; set; }
        public string Siri { get; set; }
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
        public int? IdBidangPengkhususan { get; set; }
        public int? IdSubBidangPengkhususan { get; set; }
        public int? IdKompetensiPembelajaran { get; set; }
        public int? IdSasaranPembelajaran { get; set; }

    }
   
}
