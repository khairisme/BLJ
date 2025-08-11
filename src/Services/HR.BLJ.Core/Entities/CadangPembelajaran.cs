using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_CadangPembelajaran")]
    public class CadangPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdProgramPembelajaran { get; set; }

        [Required]
        public Guid IdPemilikKompetensi { get; set; }

        [Required]
        [StringLength(100)]
        public string SebabPerluSertai { get; set; }
    }
}
