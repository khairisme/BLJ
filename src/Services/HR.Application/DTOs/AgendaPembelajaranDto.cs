using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.DTOs
{
    public class AgendaPembelajaranResponseDto
    {
        public int Id { get; set; }
        public int IdJadualPembelajaran { get; set; }
        public DateTime? Hari { get; set; }
        public string Sesi { get; set; } = string.Empty;
        public TimeSpan? MasaMula { get; set; }
        public TimeSpan? MasaTamat { get; set; }
        public decimal? Jam { get; set; }
        public string? AktivitiYangDilakukan { get; set; }
        public int Bil { get; set; }
        public bool StatusAktif { get; set; }

    }
    public class AgendaPembelajaranCreateRequestDto
    {

        [Required(ErrorMessage = "IdJadualPembelajaran is required.")]
        public int IdJadualPembelajaran { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Hari { get; set; }

        [Required(ErrorMessage = "Sesi is required.")]
        [StringLength(10, ErrorMessage = "Sesi cannot be longer than 10 characters.")]
        public string Sesi { get; set; } = string.Empty;

        [DataType(DataType.Time)]
        public TimeSpan? MasaMula { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan? MasaTamat { get; set; }

        [Range(0, 9999.99, ErrorMessage = "Jam must be between 0 and 9999.99.")]
        public decimal? Jam { get; set; }

        [StringLength(300, ErrorMessage = "AktivitiYangDilakukan cannot be longer than 300 characters.")]
        public string? AktivitiYangDilakukan { get; set; }


    }
}
