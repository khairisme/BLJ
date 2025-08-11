using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_BahagianPeperiksaan")]
    public class BahagianPeperiksaan : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdPeperiksaan { get; set; }

        [Required]
        [StringLength(2)]
        [Column(TypeName = "char(2)")]
        public string KodRujKeputusanPeperiksaan { get; set; } = null!;

        [Required]
        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string Kod { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string Nama { get; set; } = null!;

        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? Keterangan { get; set; }

        [Required]
        public DateTime TarikhPeperiksaan { get; set; }

        [Required]
        public DateTime TarikhKeputusanPeperiksaan { get; set; }
    }
}
