using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_AgendaPembelajaran")]
    public class AgendaPembelajaran : BaseEntity
    {
       
        public int IdJadualPembelajaran { get; set; }

   
        public DateTime? Hari { get; set; }

      
        public string Sesi { get; set; } = string.Empty;

     
        public TimeSpan? MasaMula { get; set; }

       
        public TimeSpan? MasaTamat { get; set; }

      
        public decimal? Jam { get; set; }

      
        public string? AktivitiYangDilakukan { get; set; }

    }
}
