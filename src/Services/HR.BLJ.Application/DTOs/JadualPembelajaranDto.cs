using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class JadualPembelajaranResponseDto
    {
        public int Id { get; set; }
        public int IdProgramPembelajaran { get; set; }

        public int Siri { get; set; }

        public DateTime TarikhMulaPembelajaran { get; set; }

        public TimeSpan MasaMulaPembelajaran { get; set; }
        public DateTime TarikhTamatPembelajaran { get; set; }

        public TimeSpan MasaTamatPembelajaran { get; set; }

        public int? JumlahJam { get; set; }

        
        public string? LokasiProgram { get; set; }
        public int Bil { get; set; }

    }
    public class JadualPembelajaranCreateRequestDto
    {

        
            [Required]
            public int IdProgramPembelajaran { get; set; }

            [Required]
            public int Siri { get; set; }

            [Required]
            public DateTime TarikhMulaPembelajaran { get; set; }

            [Required]
            public TimeSpan MasaMulaPembelajaran { get; set; }

            [Required]
            public DateTime TarikhTamatPembelajaran { get; set; }

            [Required]
            public TimeSpan MasaTamatPembelajaran { get; set; }

            public int? JumlahJam { get; set; }

            public string? LokasiProgram { get; set; }

            //[Required]
            //[MaxLength(2)]
            //public string KodRujStatus { get; set; }

           


    }

   
}
