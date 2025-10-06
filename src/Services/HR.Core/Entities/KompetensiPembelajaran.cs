using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_KompetensiPembelajaran")]
    public class KompetensiPembelajaran : BaseEntity
    {
       

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public int IdRujJenisKompetensi { get; set; }
        [Required]
        public int IdKompetensi { get; set; }
        [Required]
        public int IdRujSkalaKompetensi { get; set; }
        //[Required]
        //public int KodRujStatus { get; set; }

        [NotMapped]
        public bool StatusAktif { get; set; }

    }
}
