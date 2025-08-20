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

    }
}
