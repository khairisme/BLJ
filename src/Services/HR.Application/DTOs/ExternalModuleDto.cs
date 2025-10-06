using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class ExternalResponseDto
    {
        
        public string Kod { get; set; } = string.Empty;
       
        public string? Nama { get; set; }
      

    }

    public class RujKategoriProgramPembelajaranResponseDto
    {
        public string Kod { get; set; } = string.Empty;

        public string? Nama { get; set; }


        public string KodKategoriProgramPembelajaranInduk { get; set; } = string.Empty;


    }

    public class BidangPengkhususanResponseDto
    {
        public string Kod { get; set; }
        public string Nama { get; set; }
        public string KodInduk { get; set; }
    }
    public class UnitOrganisasResponseiDTO
    {
        public int Id { get; set; }
        public string KodRujKategoriUnitOrganisasi { get; set; }
        public string Kod { get; set; }
        public string Nama { get; set; }
    }

    public class ExternalPDPResponseDto
    {

        public int Id { get; set; } 

        public string? Nama { get; set; }


    }
}
