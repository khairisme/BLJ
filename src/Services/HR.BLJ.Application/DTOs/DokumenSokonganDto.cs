using Microsoft.AspNetCore.Http;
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

    public class DokumenSokonganRequestDto
    {
        [Required]
        public int IdRekodPembelajaran { get; set; }

        [Required]
        public string KodRujKategoriDokumen { get; set; }

        public string KodRujJenisDokumen { get; set; }

        [Required]
        public IFormFile File { get; set; }

        //[Required]
        //public Guid UserId { get; set; }  // for folder structure
    }
}


