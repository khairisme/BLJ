using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_RekodPembelajaran")]
    public class RekodPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public Guid IdPeserta { get; set; }

        [Required]
        public DateTime TarikhMula { get; set; }

        [Required]
        public DateTime TarikhTamat { get; set; }

        [StringLength(100)]
        public string Status { get; set; }

        [StringLength(500)]
        public string Catatan { get; set; }

    }
}
