using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class DokumenSokonganResponseDto
    {
        public int Bil { get; set; }
        public int Id { get; set; }
        public string NamaDokumen { get; set; }
        public string JenisDokumen { get; set; }   
        public string Pautan { get; set; }
    }


}
