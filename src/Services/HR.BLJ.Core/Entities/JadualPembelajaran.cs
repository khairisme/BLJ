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
        public DateTime TarikhMulaPembelajaran { get; set; }

        [Required]
        public TimeSpan MasaMulaPembelajaran { get; set; }

        [Required]
        public DateTime TarikhTamatPembelajaran { get; set; }

        [Required]
        public TimeSpan MasaTamatPembelajaran { get; set; }

        public int? JumlahJam { get; set; }

        [MaxLength(1000)]
        public string? LokasiProgram { get; set; }

        //[Required, MaxLength(2)]
        //public string KodRujStatus { get; set; }

        [NotMapped]
        public bool StatusAktif { get; set; }

    }
}
