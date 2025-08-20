using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_JadualPembelajaran")]
    public class JadualPembelajaran : BaseEntity
    {
        [Required]
        public int IdProgramPembelajaran { get; set; }
        [Required]
        public int Siri { get; set; }

        [Required]
        public DateTime TarikhMula { get; set; }

        [Required]
        public DateTime TarikhTamat { get; set; }

        [Required]
        [StringLength(100)]
        public string Tempat { get; set; }
        [Required]
        public int JumlahHari { get; set; }

    }
}
