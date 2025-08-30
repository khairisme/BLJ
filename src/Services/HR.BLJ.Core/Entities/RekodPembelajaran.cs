using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_RekodPembelajaran")]
    public class RekodPembelajaran : BaseEntity
    {



        [Required]
        public int IdProgramPembelajaran { get; set; }
        [Required]
        public string KodRujStatus { get; set; } = string.Empty;
        [Required]
        public int IdJadualPembelajaran { get; set; }
        [Required]
        public Guid IdPemilikKompetensi { get; set; }
        [Required]
        public bool Kehadiran { get; set; }
        

    }
}
