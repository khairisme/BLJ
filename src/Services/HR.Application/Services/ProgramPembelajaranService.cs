using HR.BLJ.Application.DTOs;
using HR.BLJ.Application.Interfaces;
using HR.BLJ.Core.Entities;
using HR.BLJ.Core.Interfaces;
using HR.BLJ.Infrastructure.Data.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.BLJ.Application.Services
{
    public class ProgramPembelajaranService : IProgramPembelajaranService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HRDbContext _dbContext;
        private readonly ILogger<ProgramPembelajaranService> _logger;
        public ProgramPembelajaranService(IUnitOfWork unitOfWork, HRDbContext dbContext, ILogger<ProgramPembelajaranService> logger)
        {
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
            _logger = logger;
        }

        #region GetRujProgramPembelajaran External Module come from TAJ_RujProgramPembelajaran(For Program Pembelajaran  radio button)
        /// <summary>
        /// Fetches RujProgramPembelajaran data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetRujProgramPembelajaran()
        {

            _logger.LogInformation("GetRujProgramPembelajaran: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalResponseDto>
                {
                    new ExternalResponseDto { Kod = "01", Nama = "Berjadual" },
                    new ExternalResponseDto { Kod = "02", Nama = "Atas Permintaan" },
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetRujProgramPembelajaran: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetRujProgramPembelajaran: Failed to retrieve data");
                throw;
            }

        }
        #endregion


        #region  GetPengkelasanPembelajaranAsync External Module come from TAJ_RujPengkelasanPembelajaran (For Pengkelasan Pembelajaran dropdown)

        /// <summary>
        /// Fetches Pengkelasan Pembelajaran dropdown  data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetPengkelasanPembelajaranAsync()
        {

            _logger.LogInformation("GetPengkelasanPembelajaran: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalResponseDto>
                {
                    new ExternalResponseDto { Kod = "01", Nama = "Generik" },
                    new ExternalResponseDto { Kod = "02", Nama = "Fungsian" }
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetPengkelasanPembelajaran: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetPengkelasanPembelajaran: Failed to retrieve data");
                throw;
            }

        }
        #endregion

        #region GetJenisPembelajaranAsync External Module External Module come from TAJ_RujKlusterProgramPembelajaran (For Jenis Pembelajaran dropdown)

        /// <summary>
        /// Fetches RujKlusterProgramPembelajaran data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetJenisPembelajaranAsync()
        {


            _logger.LogInformation("GetJenisPembelajaranAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalResponseDto>
                {
                    new ExternalResponseDto { Kod = "01", Nama = "Umum" },
                    new ExternalResponseDto { Kod = "02", Nama = "Mandatori" },
                    new ExternalResponseDto { Kod = "03", Nama = "Program Transformasi Minda" }
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetJenisPembelajaranAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetJenisPembelajaranAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion

        #region GetKategoriPembelajaranAsync  External Module External Module come from TAJ_RujKategoriProgramPembelajaran(For Kategori Pembelajaran  dropdown)

        /// <summary>
        /// Fetches RujKategoriProgramPembelajaran data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<RujKategoriProgramPembelajaranResponseDto>> GetKategoriPembelajaranAsync()
        {


            _logger.LogInformation("GetKategoriPembelajaranAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = _data;

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                
                _logger.LogInformation("GetKategoriPembelajaranAsync: Successfully processed {Count} KodKategoriProgramPembelajaranInduk records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetKategoriPembelajaranAsync: Failed to retrieve data");
                throw;
            }

        }

        #endregion
        
        private static readonly List<RujKategoriProgramPembelajaranResponseDto> _data = new()
        {
            new() { Kod = "01", Nama = "Kursus", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "02", Nama = "Seminar", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "03", Nama = "Konvensyen", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "04", Nama = "Bengkel/ Workshop", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "05", Nama = "Forum", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "06", Nama = "Simposium", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "07", Nama = "Kolokium", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "08", Nama = "Lawatan Rasmi/ Korporat/ Sambil Belajar", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "09", Nama = "Klinik Kaunseling", KodKategoriProgramPembelajaranInduk = "01" },
            new() { Kod = "10", Nama = "Sesi Pembelajaran", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "11", Nama = "Sesi Pembelajaran PTK", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "12", Nama = "Sesi Pembelajaran di peringkat Kementerian/ Jabatan, Bahagian, Cawangan dan Seksyen", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "13", Nama = "Sesi Perkongsian Ilmu di peringkat Kementerian/ Jabatan, Bahagian, Cawangan dan Seksyen", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "14", Nama = "Program “Executive Talk” anjuran INTAN atau program yang seumpananya", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "15", Nama = "Perhimpunan Bulanan Kementerian/ Jabatan, Bahagian, Bahagian dan Cawangan", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "16", Nama = "Program Penerapan Nilai-nilai Murni dan Ceramah-ceramah khas pada bulan Ramadhan", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "17", Nama = "Program Sambutan/ Program Khas Sambutan Bulan-bulan Islam/ Perayaan yang mengandungi Ucapan/ Ceramah/ Forum", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "18", Nama = "Pertemuan Mentor dan Menti", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "19", Nama = "Sesi Perbincangan/ Perkongsian Idea Pengurusan Tertinggi/ Tetamu Jemputan Khas/ Pembentangan Kertas Kerja di Seminar, Konvensyen, Simposium, Persidangan", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "20", Nama = "Sesi Kaunseling Persidangan", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "21", Nama = "Menyampaikan ceramah di dalam Kursus/ Bengkel (Modul yang pertama kali dibentangkan atas tajuk yang sama saja diambil kira)", KodKategoriProgramPembelajaranInduk = "10" },
            new() { Kod = "22", Nama = "Pembelajaran Kendiri", KodKategoriProgramPembelajaranInduk = "22" },
            new() { Kod = "23", Nama = "Penggunaan portal e-Pembelajaran Sektor Awam (EPSA) – www.epsa.intan.my", KodKategoriProgramPembelajaranInduk = "22" },
            new() { Kod = "24", Nama = "Penggunaan Pangkalan Reposotori Ilmu Sumber Manusia (PRISMA-HRMIS)", KodKategoriProgramPembelajaranInduk = "22" },
            new() { Kod = "25", Nama = "Pembacaan buku-buku ilmiah dalam Bahasa Malaysia dan Bahasa Inggeris (Buku biasa/ bentuk fizikal atau e-book)", KodKategoriProgramPembelajaranInduk = "22" }
        };
        #region GetSubKategoriPembelajaranAsync External Module will come from TAJ_RujKategoriProgramPembelajaran(For Sub Kategori Pembelajaran dropdown)

        /// <summary>
        /// Fetches RujSubKategoriProgramPembelajaran data from an external API
        /// </summary>
        /// <param name="kod"></param>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetSubKategoriPembelajaranAsync(string kodKategoriProgramPembelajaranInduk)
        {


            _logger.LogInformation("GetSubKategoriPembelajaranAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = string.IsNullOrEmpty(kodKategoriProgramPembelajaranInduk)
                             ? _data.Select(x => new ExternalResponseDto { Kod = x.Kod, Nama = x.Nama }).ToList()
                             : _data.Where(x => x.KodKategoriProgramPembelajaranInduk == kodKategoriProgramPembelajaranInduk)
                                    .Select(x => new ExternalResponseDto { Kod = x.Kod, Nama = x.Nama })
                                    .ToList();

                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetSubKategoriPembelajaranAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSubKategoriPembelajaranAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion

        private static readonly List<BidangPengkhususanResponseDto> _bidangPengkhususanData = new()
        {
            new() { Kod = "5", Nama = "Perubatan Am", KodInduk = "5" },
            new() { Kod = "6", Nama = "Ortopedik", KodInduk = "5" },
           
            // 👉 Add more rows as per your table PDP_BidangPengkhususan
        };

        #region GetBidangPengkhususanAsync External Module External Module will come from PDP_BidangPengkhususan(For Bidang Pengkhususan dropdown)
        /// <summary>
        /// Fetches BidangPengkhususan data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<BidangPengkhususanResponseDto>> GetBidangPengkhususanAsync()
        {


            _logger.LogInformation("GetBidangPengkhususanAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = _bidangPengkhususanData;

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetBidangPengkhususanAsync: Successfully processed {Count} KodInduk records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetBidangPengkhususanAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion

        #region GetSubBidangPengkhususanAsync  External Module come from PDP_BidangPengkhususan(For Sub Bidang Pengkhususan dropdown)
        /// <summary>
        /// Fetches SubBidangPengkhususan data from an external API
        /// </summary>
        /// <param name="kod"></param>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetSubBidangPengkhususanAsync(string kodInduk)
        {


            _logger.LogInformation("GetSubBidangPengkhususanAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = string.IsNullOrEmpty(kodInduk)
                             ? _bidangPengkhususanData.Select(x => new ExternalResponseDto { Kod = x.Kod, Nama = x.Nama }).ToList()
                             : _bidangPengkhususanData.Where(x => x.KodInduk == kodInduk)
                                    .Select(x => new ExternalResponseDto { Kod = x.Kod, Nama = x.Nama })
                                    .ToList();

                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetSubBidangPengkhususanAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSubBidangPengkhususanAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion

        #region GetStrukturPembelajaranAsync External Module come from TAJ_RujStrukturPembelajaran(For Struktur Pembelajaran dropdown)
        /// <summary>
        /// Fetches StrukturPembelajaran data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetStrukturPembelajaranAsync()
        {


            _logger.LogInformation("GetStrukturPembelajaranAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalResponseDto>
                {
                    new ExternalResponseDto { Kod = "01", Nama = "Struktur-1" },
                    new ExternalResponseDto { Kod = "02", Nama = "Struktur-2" },
                   
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetStrukturPembelajaranAsync: Successfully processed {Count} KodInduk records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetStrukturPembelajaranAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion


        private readonly List<UnitOrganisasResponseiDTO> _unitOrganisasdataDto = new()
    {
        new UnitOrganisasResponseiDTO {Id=1,KodRujKategoriUnitOrganisasi = "0000", Kod = "PAP00-000-000-000-000-000-000-0000", Nama = "KERAJAAN MALAYSIA" },
        new UnitOrganisasResponseiDTO {Id=2,KodRujKategoriUnitOrganisasi = "0000", Kod = "PAP000-000-0000000", Nama = "KERAJAAN MALAYSIA" },
        new UnitOrganisasResponseiDTO {Id=3,KodRujKategoriUnitOrganisasi = "0001", Kod = "PAP101-000-0000000", Nama = "JABATAN PERDANA MENTERI" },
        new UnitOrganisasResponseiDTO {Id=4,KodRujKategoriUnitOrganisasi = "0002", Kod = "PAP101-112-0000000", Nama = "JABATAN PERKHIDMATAN AWAM" },
        new UnitOrganisasResponseiDTO {Id=5,KodRujKategoriUnitOrganisasi = "0003", Kod = "BBN04-210-501-001-001-000-000-0000", Nama = "BAHAGIAN AUDIT DALAM" },
        new UnitOrganisasResponseiDTO {Id=6,KodRujKategoriUnitOrganisasi = "0006", Kod = "BBN04-210-501-001-006-000-000-0000", Nama = "PEJABAT TIMBALAN KETUA PEGAWAI EKSEKUTIF (PENGURUSAN & KEUSAHAWANAN)" },
        new UnitOrganisasResponseiDTO {Id=7,KodRujKategoriUnitOrganisasi = "0006", Kod = "PAP101-112-0000001", Nama = "PEJABAT KETUA PENGARAH" },
        new UnitOrganisasResponseiDTO {Id=8,KodRujKategoriUnitOrganisasi = "0006", Kod = "PAP101-112-0000002", Nama = "PEJABAT TIMBALAN KETUA PENGARAH" },
        new UnitOrganisasResponseiDTO {Id=9,KodRujKategoriUnitOrganisasi = "0003", Kod = "PAP101-112-0000003", Nama = "BAHAGIAN PERJAWATAN DAN ORGANISASI" },
        new UnitOrganisasResponseiDTO {Id=10,KodRujKategoriUnitOrganisasi = "0003", Kod = "PAP101-112-0000004", Nama = "BAHAGIAN DIGITAL DAN TEKNOLOGI MAKLUMAT" },
        new UnitOrganisasResponseiDTO {Id=11,KodRujKategoriUnitOrganisasi = "0003", Kod = "PAP101-112-0000005", Nama = "BAHAGIAN KHIDMAT PENGURUSAN" },
        new UnitOrganisasResponseiDTO {Id=12,KodRujKategoriUnitOrganisasi = "0006", Kod = "PAP101-112-0000006", Nama = "PEJABAT PENGARAH" },
        new UnitOrganisasResponseiDTO {Id=13,KodRujKategoriUnitOrganisasi = "0005", Kod = "PAP101-112-0000007", Nama = "CAWANGAN PERJAWATAN" },
        new UnitOrganisasResponseiDTO {Id=14,KodRujKategoriUnitOrganisasi = "0001", Kod = "PAP123-000-0000000", Nama = "KEMENTERIAN KESIHATAN MALAYSIA" },
        new UnitOrganisasResponseiDTO {Id=15,KodRujKategoriUnitOrganisasi = "0001", Kod = "PAP136-000-0000000", Nama = "KEMENTERIAN PENGANGKUTAN" },
        new UnitOrganisasResponseiDTO {Id=16, KodRujKategoriUnitOrganisasi = "0019", Kod = "PAP101-112-0000012", Nama = "SEKTOR DASAR SKIM PERKHIDMATAN" }
    };

        #region  External Module

        /// <summary>
        /// Fetches UnitOrganisasi data from an external API
        /// </summary>
        /// <param name="agensiId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<UnitOrganisasResponseiDTO>> GetUnitOrganisasiAsync()
        {
            //_logger.LogInformation("GetUnitOrganisasiAsync: filtering for KodRujKategoriUnitOrganisasi = {KodKategori}", kodKategori);

            //return await Task.FromResult(
            //    string.IsNullOrEmpty(kodKategori)
            //        ? _unitOrganisasdataDto
            //        : _unitOrganisasdataDto.Where(x => x.KodRujKategoriUnitOrganisasi == kodKategori).ToList()
            //);


            _logger.LogInformation("GetUnitOrganisasiAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data


                var result = Task.FromResult(
                    
                         _unitOrganisasdataDto
                       .ToList()
                );

                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetUnitOrganisasiAsync: Successfully processed {Count} nama records", result.Result.Count);

                return result.Result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetUnitOrganisasiAsync: Failed to retrieve data");
                throw;
            }
        }
        #endregion

        #region External Module
        /// <summary>
        /// Fetches RujStatus data from an external API
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExternalResponseDto>> GetRujStatusAsync()
        {

            _logger.LogInformation("GetRujStatusAsync: Called in service");

            try
            {
                //  Placeholder for external API call
                // using (var client = new HttpClient())
                // {
                //     var response = await client.GetAsync("https://external-api-url.com/endpoint");
                //     response.EnsureSuccessStatusCode();
                //     var json = await response.Content.ReadAsStringAsync();
                //     var data = JsonConvert.DeserializeObject<List<ExternalResponseDto>>(json);
                //     _logger.LogInformation("Retrieved {Count} records from external API", data.Count);
                //     return data;
                // }

                //  For now return hardcoded static data

                var result = new List<ExternalResponseDto>
                {
                    new ExternalResponseDto { Kod = "01", Nama = "Draf" },
                    new ExternalResponseDto { Kod = "02", Nama = "Baharu" },
                    new ExternalResponseDto {  Kod = "03", Nama = "Permohonan Lengkap" },
                    new ExternalResponseDto { Kod = "04", Nama = "Perlu Dikemas Kini Semula"},
                    new ExternalResponseDto {  Kod = "05", Nama = "Disahkan" },
                    new ExternalResponseDto { Kod = "06", Nama = "Tidak Disahkan" },
                    new ExternalResponseDto { Kod = "07", Nama = "Diluluskan" },
                   new ExternalResponseDto {Kod = "08", Nama = "Tidak Diluluskan"  },
                };

                // Simulate async return
                await Task.Yield(); // or Task.Delay(1) if you want
                _logger.LogInformation("GetRujStatusAsync: Successfully processed {Count} nama records", result.Count);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetRujStatusAsync: Failed to retrieve data");
                throw;
            }

        }
        #endregion


        /// <summary>
        /// Searches ProgramPembelajaran with filters and pagination
        /// </summary>
        /// <param name="search"></param>
        /// <returns>SenaraiRekodPembelajaranRequestDto</returns>
        public async Task<PagedResult<SenaraiRekodPembelajaranResponseDto>> SearchAsync(SenaraiRekodPembelajaranRequestDto search)
        {
            _logger.LogInformation("SearchAsync: Called in service");

            try
            {
                var query = from p in _dbContext.ProgramPembelajaran
                            join Jadual in _dbContext.JadualPembelajaran
                                on p.Id equals Jadual.IdProgramPembelajaran
                            join Rekod in _dbContext.RekodPembelajaran
                                on p.Id equals Rekod.IdProgramPembelajaran
                           
                            select new
                            {
                                Id = p.Id,
                                KodProgramPembelajaran = p.KodRujProgramPembelajaran,
                                KodPembelajaran = p.KodPembelajaran,
                                IdAgensiPenganjur = p.IdAgensiPenganjur,
                                AgensiPenganjur = p.IdAgensiPenganjur,
                                PengkelasanPembelajaran = p.KodRujPengkelasanPembelajaran,
                                KategoriPembelajaran = p.KodKategoriPembelajaran,
                                JenisKlusterPembelajaran = p.KodRujKlusterProgramPembelajaran.ToString(),
                                StatusAktif = p.StatusAktif ? "Aktif" : "Tidak Aktif",
                                Tahun = Jadual != null ? Jadual.TarikhMulaPembelajaran.Year : (int?)null,
                                TarikhMulaPembelajaran = Jadual != null ? Jadual.TarikhMulaPembelajaran : (DateTime?)null,
                                TarikhTamatPembelajaran = Jadual != null ? Jadual.TarikhTamatPembelajaran : (DateTime?)null,
                                JumlahJam = Jadual != null ? Jadual.JumlahJam : null,
                                NamaPembelajaran = p.NamaPembelajaran,
                                KodRujStatus = Rekod.KodRujStatus
                            };

                // Apply filters (same as your code)...
                if (!string.IsNullOrEmpty(search.Program))
                    query = query.Where(x => x.KodProgramPembelajaran == search.Program);

                if (search.Tahun.HasValue)
                    query = query.Where(x => x.Tahun == search.Tahun.Value);

                if (!string.IsNullOrEmpty(search.Pengkelasan))
                    query = query.Where(x => x.PengkelasanPembelajaran == search.Pengkelasan);

                if (!string.IsNullOrEmpty(search.Kategori))
                    query = query.Where(x => x.KategoriPembelajaran == search.Kategori);

                if (!string.IsNullOrEmpty(search.Jenis))
                    query = query.Where(x => x.JenisKlusterPembelajaran == search.Jenis);

                if (!string.IsNullOrEmpty(search.Status))
                    query = query.Where(x => x.KodRujStatus == search.Status);

                if (!string.IsNullOrEmpty(search.Kod))
                    query = query.Where(x => x.KodPembelajaran.Contains(search.Kod));

                if (!string.IsNullOrEmpty(search.Nama))
                    query = query.Where(x => x.NamaPembelajaran.Contains(search.Nama));

                // ⚡ Pagination
                var totalCount = await query.CountAsync();
                var skip = (search.PageNumber - 1) * search.PageSize;
                var programList = await query.Skip(skip).Take(search.PageSize).ToListAsync();

                // Fetch reference data
                var agensiList = await GetUnitOrganisasiAsync();
                var pengkelasanList = await GetPengkelasanPembelajaranAsync();
                var jenisList = await GetJenisPembelajaranAsync();
                var kategoriList = await GetKategoriPembelajaranAsync();
                var rujStatus = await GetRujStatusAsync();

                // Map
                var items = (from prog in programList
                             join agensi in agensiList on prog.IdAgensiPenganjur.ToString() equals agensi.Kod into agensiGroup
                             from agensi in agensiGroup.DefaultIfEmpty()
                             join pengkelasan in pengkelasanList on prog.PengkelasanPembelajaran equals pengkelasan.Kod into pengkelasanGroup
                             from pengkelasan in pengkelasanGroup.DefaultIfEmpty()
                             join kluster in jenisList on prog.JenisKlusterPembelajaran equals kluster.Kod into klusterGroup
                             from kluster in klusterGroup.DefaultIfEmpty()
                             join kategori in kategoriList on prog.KategoriPembelajaran equals kategori.KodKategoriProgramPembelajaranInduk into kategoriGroup
                             from kategori in kategoriGroup.DefaultIfEmpty()
                             join status in rujStatus on prog.KodRujStatus equals status.Kod into statusGroup
                             from status in statusGroup.DefaultIfEmpty()
                             select new
                             {
                                 prog,
                                 agensi,
                                 pengkelasan,
                                 kluster,
                                 kategori,
                                 status
                             })
                             .Select((x, index) => new SenaraiRekodPembelajaranResponseDto
                             {
                                 Bil = index + 1, // serial number starts at 1
                                 Id = x.prog.Id,
                                 Tahun = x.prog.Tahun ?? 0,
                                 AgensiPenganjur = x.agensi?.Nama ?? "N/A",
                                 PengkelasanPembelajaran = x.pengkelasan?.Nama ?? x.prog.PengkelasanPembelajaran,
                                 KategoriPembelajaran = x.kategori?.Nama ?? x.prog.KategoriPembelajaran,
                                JenisKlusterPembelajaran = x.kluster?.Nama ?? x.prog.JenisKlusterPembelajaran,
                                 NamaPembelajaran = x.prog.NamaPembelajaran,
                                 TarikhMula = x.prog.TarikhMulaPembelajaran ?? DateTime.MinValue,
                                 TarikhTamat = x.prog.TarikhTamatPembelajaran ?? DateTime.MinValue,
                                 JumlahJam = x.prog.JumlahJam??0 ,
                                 StatusRekod = x.status?.Nama ?? x.prog.KodRujStatus
                             }).ToList();

                _logger.LogInformation("SearchAsync: Returning page {PageNumber} of size {PageSize}, total {TotalCount} records",
                    search.PageNumber, search.PageSize, totalCount);

                return new PagedResult<SenaraiRekodPembelajaranResponseDto>
                {
                    TotalCount = totalCount,
                    PageNumber = search.PageNumber,
                    PageSize = search.PageSize,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SearchAsync: Failed to retrieve data");
                throw;
            }
        }


        /// <summary>
        /// Get ProgramPembelajaran by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>ProgramPembelajaranResponseDto</returns>
        public async Task<ProgramPembelajaranResponseDto> GetByIdAsync(int Id)
        {
            _logger.LogInformation("SearchByIdAsync: Called in service");

            try
            {
                var result = await (
                    from p in _dbContext.ProgramPembelajaran
                    join Jadual in _dbContext.JadualPembelajaran
                        on p.Id equals Jadual.IdProgramPembelajaran
                    join Rekod in _dbContext.RekodPembelajaran
                        on p.Id equals Rekod.IdProgramPembelajaran
                   
                    where p.Id == Id
                    select new ProgramPembelajaranResponseDto
                    {
                        Id = p.Id,
                        KodProgramPembelajaran = p.KodRujProgramPembelajaran,
                        KodRujPembelajaran = p.KodPembelajaran,
                        NamaPembelajaran = p.NamaPembelajaran,
                      //  Siri = p.Siri,
                        KodRujPengkelasanPembelajaran = p.KodRujPengkelasanPembelajaran,
                        KodKategoriPembelajaran = p.KodKategoriPembelajaran,
                        KodSubKategoriPembelajaran = p.KodSubKategoriPembelajaran,
                      //  IdJenisPembelajaran = p.IdJenisPembelajaran,
                        Keterangan = p.Keterangan,
                        Objektif = p.Objektif,
                        IdAgensiPenganjur = p.IdAgensiPenganjur,
                        NamaLainLainAgensi = p.NamaLainLainAgensi,
                        IdPengendaliPembelajaran = p.IdPengendaliPembelajaran,
                        NamaLainLainPengendali = p.NamaLainLainPengendali,
                        KodBidangPengkhususan = p.KodBidangPengkhususan,
                        KodSubBidangPengkhususan = p.KodSubBidangPengkhususan
                        //IdKompetensiPembelajaran = p.IdKompetensiPembelajaran,
                        //IdSasaranPembelajaran = p.IdSasaranPembelajaran
                    }
                ).FirstOrDefaultAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SearchAsync: Failed to retrieve data");
                throw;
            }
        }
        /// <summary>
        /// Soft delete ProgramPembelajaran by setting StatusAktif to false
        /// </summary>
        /// <param name="id"></param>
        /// <returns>bool</returns>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("SoftDeleteAsync: Attempting to delete record with Id={Id}", id);
                var entity = await _dbContext.ProgramPembelajaran
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("SoftDeleteAsync: No record found for Id={Id}", id);
                    return false;
                }

                entity.StatusAktif = false;
                
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("SoftDeleteAsync: Successfully deleted record with Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SoftDeleteAsync: Error occurred while deleting record with Id={Id}", id);
                throw;
            }
        }



        #region Create  ProgramPembelajaran  

        /// <summary>
        /// Creates a new ProgramPembelajaran record
        /// </summary>
        /// <param name="request"></param>
        /// <returns>int</returns>
        public async Task<int> CreateAsync(ProgramPembelajaranCreateDto request)
        {
            _logger.LogInformation("CreateAsync: Creating new ProgramPembelajaran record");
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = new ProgramPembelajaran
                {
                    KodRujProgramPembelajaran = request.KodRujProgramPembelajaran,
                    KodPembelajaran = request.KodPembelajaran,
                    NamaPembelajaran = request.NamaPembelajaran,
                    KodRujPengkelasanPembelajaran = request.KodRujPengkelasanPembelajaran,
                    KodRujKlusterProgramPembelajaran = request.KodRujKlusterProgramPembelajaran,
                    KodKategoriPembelajaran = request.KodKategoriPembelajaran,
                    KodSubKategoriPembelajaran = request.KodSubKategoriPembelajaran,
                    KodBidangPengkhususan = request.KodBidangPengkhususan,
                    KodSubBidangPengkhususan = request.KodSubBidangPengkhususan,
                    KodRujStrukturPembelajaran = request.KodRujStrukturPembelajaran,
                    Keterangan = request.Keterangan,
                    Objektif = request.Objektif
                  
                };

                await _unitOfWork.Repository<ProgramPembelajaran>().AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                RekodPembelajaran obj = new RekodPembelajaran();
                obj.IdProgramPembelajaran = entity.Id;
                obj.KodRujStatus = "01";
                obj.IdPemilikKompetensi= request.IdPemilikKompetensi;
                obj.Kehadiran = false;
               

                await _unitOfWork.Repository<RekodPembelajaran>().AddAsync(obj);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("CreateAsync: ProgramPembelajaran created successfully with Id {Id}", entity.Id);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CreateAsync: Failed to create ProgramPembelajaran record");
                throw;
            }
        }

        #endregion

        /// <summary>
        /// Updates Agensi Penganjur for a ProgramPembelajaran record
        /// </summary>
        /// <param name="request"></param>
        /// <returns>int</returns>
        public async Task<int> UpdateAgensiPenganjurAsync(UpdateAgensiPenganjurDto request)
        {
            _logger.LogInformation("UpdateAgensiPenganjurAsync: Update Agensi Penganjur record");
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = await _dbContext.ProgramPembelajaran.FindAsync(request.IdProgramPembelajaran);
                if (entity == null) throw new KeyNotFoundException("Program Pembelajaran not found");

                entity.IdAgensiPenganjur = request.IdAgensiPenganjur;
                entity.NamaLainLainAgensi = request.NamaLainLainAgensi;
                entity.IdPinda = Guid.NewGuid();
                entity.TarikhPinda = DateTime.UtcNow;

                _dbContext.ProgramPembelajaran.Update(entity);
                await _dbContext.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("UpdateAgensiPenganjurAsync: ProgramPembelajaran AgensiPenganjur updated successfully with Id {Id}", request.IdProgramPembelajaran);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "UpdateAgensiPenganjurAsync: Failed to update ProgramPembelajaran AgensiPenganjur record");
                throw;
            }
        }

        /// <summary>
        /// Updates Pengendali for a ProgramPembelajaran record
        /// </summary>
        /// <param name="request"></param>
        /// <returns>int</returns>
        public async Task<int> UpdatePengendaliAsync(UpdatePengendaliDto request)
        {
            _logger.LogInformation("UpdatePengendaliAsync: Update Pengendali record");
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = await _dbContext.ProgramPembelajaran.FindAsync(request.IdProgramPembelajaran);
                if (entity == null) throw new KeyNotFoundException("Program Pembelajaran not found");

                entity.IdPengendaliPembelajaran = request.IdPengendaliPembelajaran;
                entity.NamaLainLainPengendali = request.NamaLainLainPengendali;
                entity.IdPinda = Guid.NewGuid();
                entity.TarikhPinda = DateTime.UtcNow;

                _dbContext.ProgramPembelajaran.Update(entity);
                await _dbContext.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("UpdatePengendaliAsync: ProgramPembelajaran Pengendali updated successfully with Id {Id}", request.IdProgramPembelajaran);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "UpdatePengendaliAsync: Failed to update ProgramPembelajaran Pengendali record");
                throw;
            }
        }
        /// <summary>
        /// Check for duplicate KodPembelajaran
        /// </summary>
        /// <param name="kodPembelajaran"></param>
        /// <returns>int</returns>
        public async Task<int> CheckDuplicateKodPembelajaranAsync(string kodPembelajaran)
        {
            _logger.LogInformation("CheckDuplicateKodPembelajaranAsync: Duplicate checking");
            

            try
            {
                var entity = await _dbContext.ProgramPembelajaran.FirstOrDefaultAsync(x => x.KodPembelajaran == kodPembelajaran.Trim());
                if (entity == null)
                    return 0;
                else 
                    return entity.Id;


            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "CheckDuplicateKodPembelajaranAsync: Failed to retrieve data");
                throw;
            }
        }

        #region GetKodPembelajaran(Kod Pembelajaran dropdown for search screen)
        /// <summary>
        /// Retrieves the list of all unique available "KodPembelajaran"
        /// </summary>
        /// <returns>List<string></returns>
        public async Task<List<string>> GetKodPembelajaranAsync()
        {
            _logger.LogInformation("GetKodPembelajaranAsync: Called in service");
            try
            {
                var data = await _unitOfWork.Repository<ProgramPembelajaran>().GetAllAsync();

                _logger.LogInformation("GetKodPembelajaranAsync: Retrieved {Count} records from database", data.Count());

                var result = data
            .Select(x => x.KodPembelajaran)
            .ToList();

                _logger.LogInformation("GetKodPembelajaranAsync: Successfully processed {Count} tahun records", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetKodPembelajaranAsync: Failed to retrieve  data");
                throw;
            }
        }
        #endregion
    }
}
