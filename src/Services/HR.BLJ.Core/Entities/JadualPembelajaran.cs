using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_JadualPembelajaran")]
    public class JadualPembelajaran : BaseEntity
    {
       
        public int IdProgramPembelajaran { get; set; }

     
        public int IdRekodPembelajaran { get; set; }

       
        public DateTime TarikhBukaPermohonan { get; set; }

       
        public DateTime TarikhTutupPermohonan { get; set; }

       
        public DateTime TarikhMulaPembelajaran { get; set; }

       
        public DateTime TarikhTamatPembelajaran { get; set; }

        public TimeSpan? JumlahJam { get; set; }

       
        public string? LokasiProgram { get; set; }

    }
}
