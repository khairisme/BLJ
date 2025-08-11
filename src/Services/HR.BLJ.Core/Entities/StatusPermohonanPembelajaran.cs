using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_StatusPermohonanPembelajaran")]
    public class StatusPermohonanPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Kod { get; set; }

        [Required]
        [StringLength(100)]
        public string Nama { get; set; }

        [StringLength(200)]
        public string Keterangan { get; set; }

       
    }
}
