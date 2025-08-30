using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }


        public bool StatusAktif { get; set; }
        [Required]
        public Guid IdCipta { get; set; }

        [Required]
        public DateTime TarikhCipta { get; set; }

        public Guid? IdPinda { get; set; }

        public DateTime? TarikhPinda { get; set; }

        public Guid? IdHapus { get; set; }

        public DateTime? TarikhHapus { get; set; }
    }
}
