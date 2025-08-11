using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_JadualPembelajaran")]
    public class JadualPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public DateTime TarikhMula { get; set; }

        [Required]
        public DateTime TarikhTamat { get; set; }

        [StringLength(200)]
        public string Lokasi { get; set; }

    }
}
