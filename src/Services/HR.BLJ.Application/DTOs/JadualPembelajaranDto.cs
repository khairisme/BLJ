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
        public int IdRekodPembelajaran { get; set; }
        public DateTime TarikhBukaPermohonan { get; set; }
        public DateTime TarikhTutupPermohonan { get; set; }
        public DateTime TarikhMulaPembelajaran { get; set; }
        public DateTime TarikhTamatPembelajaran { get; set; }
        public TimeSpan? JumlahJam { get; set; }
        public string? LokasiProgram { get; set; }
        public int Bil { get; set; }

    }
    public class JadualPembelajaranCreateRequestDto
    {

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public int IdRekodPembelajaran { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TarikhBukaPermohonan { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TarikhTutupPermohonan { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TarikhMulaPembelajaran { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime TarikhTamatPembelajaran { get; set; }

        public TimeSpan? JumlahJam { get; set; }

        [MaxLength(1000, ErrorMessage = "LokasiProgram cannot exceed 1000 characters.")]
        public string? LokasiProgram { get; set; }


    }

   
}
