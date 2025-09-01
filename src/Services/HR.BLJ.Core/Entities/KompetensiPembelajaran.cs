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
        [StringLength(50)]
        public string NamaKompetensi { get; set; }


        [Required]
        [StringLength(10)]
        public string KodRujKompetensi { get; set; }
        [Required]
        [StringLength(2)]
        public string KodRujSkalaKompetensi { get; set; }


    }
}
