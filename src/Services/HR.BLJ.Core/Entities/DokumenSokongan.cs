using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_DokumenSokongan")]
    public class DokumenSokongan : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdPermohonanPembelajaran { get; set; }

        [Required]
        [StringLength(3)]
        public string KodRujKategoriDokumenSokongan { get; set; }

        [Required]
        [StringLength(255)]
        public string NamaFail { get; set; }

        [Required]
        [StringLength(500)]
        public string LaluanFail { get; set; }

    }
}
