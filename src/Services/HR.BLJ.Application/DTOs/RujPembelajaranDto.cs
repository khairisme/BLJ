using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class RujPembelajaranResponseDto
    {
        public string Kod { get; set; }
        public string Nama { get; set; }
        public string? Keterangan { get; set; }

    }
   
}
