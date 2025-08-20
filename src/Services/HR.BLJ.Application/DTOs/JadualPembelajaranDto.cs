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
        public DateTime TarikhMula { get; set; }
        public DateTime TarikhTamat { get; set; }
        public string Tempat { get; set; }
        public int JumlahHari { get; set; }
        public int Tahun { get; set; }

    }
}
