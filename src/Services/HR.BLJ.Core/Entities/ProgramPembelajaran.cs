using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR.BLJ.Core.Entities
{
    [Table("BLJ_ProgramPembelajaran")]
    public class ProgramPembelajaran : BaseEntity
    {

        [Required, StringLength(2)]
        public string KodRujProgramPembelajaran { get; set; }

        [Required, StringLength(50)]
        public string KodPembelajaran { get; set; }

        [Required, StringLength(150)]
        public string NamaPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodRujPengkelasanPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodRujKlusterProgramPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodKategoriPembelajaran { get; set; }

        [Required, StringLength(2)]
        public string KodSubKategoriPembelajaran { get; set; }

        [Required, StringLength(10)]
        public string KodBidangPengkhususan { get; set; }

        [Required, StringLength(10)]
        public string KodSubBidangPengkhususan { get; set; }

        [Required, StringLength(2)]
        public string KodRujStrukturPembelajaran { get; set; }

        [StringLength(200)]
        public string Keterangan { get; set; }

        public string Objektif { get; set; }

        [Required]
        public int IdAgensiPenganjur { get; set; }

        [StringLength(150)]
        public string NamaLainLainAgensi { get; set; }

        public int? IdPengendaliPembelajaran { get; set; }

        [StringLength(150)]
        public string NamaLainLainPengendali { get; set; }
       
       
        [NotMapped]
        public bool StatusAktif { get; set; }



    }
}
