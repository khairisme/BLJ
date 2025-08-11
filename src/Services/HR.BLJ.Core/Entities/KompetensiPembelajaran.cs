using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_KompetensiPembelajaran")]
    public class KompetensiPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public int IdKompetensi { get; set; }

        [StringLength(200)]
        public string Keterangan { get; set; }

        
    }
}
