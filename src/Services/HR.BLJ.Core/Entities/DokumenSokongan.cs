using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_DokumenSokongan")]
    public class DokumenSokongan : BaseEntity
    {
       

        [Required]
        public int IdRekodPembelajaran { get; set; }

        [Required]
        [StringLength(2)]
        public string KodRujKategoriDokumenSokongan { get; set; }

        [Required]
        [StringLength(100)]
        public string NamaDokumen { get; set; }

        [Required]
        [StringLength(200)]
        public string FormatDokumen { get; set; }

        [Required]
        [StringLength(10)]
        public string SaizDokumen { get; set; }

        [Required]
        [StringLength(100)]
        public string PautanFail { get; set; }

    }
}
