using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_PeraturanBisnes")]
    public class PeraturanBisnes : BaseEntity
    {
       

        [Required]
        [StringLength(50)]
        public string Kod { get; set; }

        [Required]
        [StringLength(200)]
        public string Nama { get; set; }

        [StringLength(500)]
        public string Keterangan { get; set; }

    }
}
