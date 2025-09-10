using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class KompetensiPembelajaranResponseDto
    {
        public int Bil { get; set; }
        public int Id { get; set; }
        public string KodRujKompetensi { get; set; }
        public string NamaKompetensi { get; set; }
        public string KodRujSkalaKompetensi { get; set; }

        public int IdProgramPembelajaran { get; set; }

        public int IdRujJenisKompetensi { get; set; }
        public int IdKompetensi { get; set; }
        public int IdRujSkalaKompetensi { get; set; }
    }


    public class KompetensiPembelajaranRequestDto
    {
        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public int IdRujJenisKompetensi { get; set; }
        [Required]
        public int IdKompetensi { get; set; }
        [Required]
        public int IdRujSkalaKompetensi { get; set; }
        //[Required]
        //public int KodRujStatus { get; set; }
    }

}
