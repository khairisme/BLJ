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
        public int IdRekodPembelajaran { get; set; }

        [Required]
        public DateTime TarikhBukaPermohonan { get; set; }

        [Required]
        public DateTime TarikhTutupPermohonan { get; set; }

        [Required]
        public DateTime TarikhMulaPembelajaran { get; set; }

        [Required]
        public DateTime TarikhTamatPembelajaran { get; set; }

        public TimeSpan? JumlahJam { get; set; }

        [StringLength(1000)]
        public string? LokasiProgram { get; set; }

    }
}
