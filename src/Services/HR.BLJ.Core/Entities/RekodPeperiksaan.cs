using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_RekodPeperiksaan")]
    public class RekodPeperiksaan : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdPeperiksaan { get; set; }

        [Required]
        public Guid IdPeserta { get; set; }

        [Required]
        [StringLength(2)]
        public string KodRujKeputusanPeperiksaan { get; set; }

        [StringLength(500)]
        public string Catatan { get; set; }

    }
}
