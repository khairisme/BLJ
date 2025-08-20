using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_RujPembelajaran")]
    public class RujPembelajaran : BaseEntity
    {
        [NotMapped]
        public new int Id { get; set; }
        public string Kod { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string? Keterangan { get; set; }
      

    }
}
