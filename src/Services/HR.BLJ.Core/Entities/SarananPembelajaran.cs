using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_SarananPembelajaran")]
    public class SarananPembelajaran : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdPermohonanPembelajaran { get; set; }

        [Required]
        public Guid IdPenyaran { get; set; }

        [Required]
        [StringLength(200)]
        public string KomenSaranan { get; set; }

        [Required]
        public bool Disyorkan { get; set; }

        
    }
}
