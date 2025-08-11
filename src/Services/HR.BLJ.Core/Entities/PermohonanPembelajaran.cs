using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_PermohonanPembelajaran")]
    public class PermohonanPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public Guid IdPemohon { get; set; }

        [Required]
        public DateTime TarikhPermohonan { get; set; }

        [Required]
        [StringLength(2)]
        public string KodRujStatusPermohonan { get; set; }

        [StringLength(500)]
        public string Sebab { get; set; }

    }
}
