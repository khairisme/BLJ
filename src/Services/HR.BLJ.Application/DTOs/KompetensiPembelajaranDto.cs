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
    }


}
