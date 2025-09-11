using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_CadangPembelajaran")]
    public class CadangPembelajaran : BaseEntity
    {
       
       
        public int IdProgramPembelajaran { get; set; }

      
        public Guid IdPemilikKompetensi { get; set; }

       
     
        public string SebabPerluSertai { get; set; }
    }
}
