using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_AgendaPembelajaran")]
    public class AgendaPembelajaran : BaseEntity
    {
        [Required]
        public int IdJadualPembelajaran { get; set; }

        [Column(TypeName = "date")]
        public DateTime? Hari { get; set; }

        [Required]
        [MaxLength(10)]
        public string Sesi { get; set; } = string.Empty;

        [Column(TypeName = "time")]
        public TimeSpan? MasaMula { get; set; }

        [Column(TypeName = "time")]
        public TimeSpan? MasaTamat { get; set; }

        [Column(TypeName = "numeric(9,2)")]
        public decimal? Jam { get; set; }

        [MaxLength(300)]
        public string? AktivitiYangDilakukan { get; set; }

    }
}
