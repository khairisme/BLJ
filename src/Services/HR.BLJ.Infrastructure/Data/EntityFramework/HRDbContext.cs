using HR.BLJ.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace HR.BLJ.Infrastructure.Data.EntityFramework;

/// <summary>
/// Entity Framework DbContext for the HR application
/// </summary>
public class HRDbContext : DbContext
{
    public HRDbContext(DbContextOptions<HRDbContext> options) : base(options)
    {
    }

    // DbSet properties for each entity
    // DbSets for easy access
    public DbSet<AgendaPembelajaran> AgendaPembelajarans { get; set; }
    public DbSet<BahagianPeperiksaan> BahagianPeperiksaan { get; set; }
    public DbSet<CadangPembelajaran> CadangPembelajaran { get; set; }
    public DbSet<DokumenSokongan> DokumenSokongan { get; set; }
    public DbSet<JadualPembelajaran> JadualPembelajaran { get; set; }
    public DbSet<KompetensiPembelajaran> KompetensiPembelajaran { get; set; }
    public DbSet<Peperiksaan> Peperiksaan { get; set; }
    public DbSet<PeraturanBisnes> PeraturanBisnes { get; set; }
    public DbSet<PermohonanPembelajaran> PermohonanPembelajaran { get; set; }
    public DbSet<ProgramPembelajaran> ProgramPembelajaran { get; set; }
    public DbSet<RekodPembelajaran> RekodPembelajaran { get; set; }
    public DbSet<RekodPeperiksaan> RekodPeperiksaan { get; set; }
    public DbSet<RujKategoriDokumenSokongan> RujKategoriDokumenSokongan { get; set; }
    public DbSet<RujPembelajaran> RujPembelajaran { get; set; }
    public DbSet<RujKategoriPeperiksaan> RujKategoriPeperiksaan { get; set; }
    public DbSet<RujKeputusanPeperiksaan> RujKeputusanPeperiksaan { get; set; }
    public DbSet<RujStatusPermohonan> RujStatusPermohonan { get; set; }
    public DbSet<SarananPembelajaran> SarananPembelajaran { get; set; }
    public DbSet<StatusPeperiksaan> StatusPeperiksaan { get; set; }
    public DbSet<StatusPermohonanPembelajaran> StatusPermohonanPembelajaran { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ensure all tables map correctly
        modelBuilder.Entity<AgendaPembelajaran>().ToTable("BLJ_AgendaPembelajaran");
        modelBuilder.Entity<BahagianPeperiksaan>().ToTable("BLJ_BahagianPeperiksaan");
        modelBuilder.Entity<CadangPembelajaran>().ToTable("BLJ_CadangPembelajaran");
        modelBuilder.Entity<DokumenSokongan>().ToTable("BLJ_DokumenSokongan");
        modelBuilder.Entity<JadualPembelajaran>().ToTable("BLJ_JadualPembelajaran");
        modelBuilder.Entity<KompetensiPembelajaran>().ToTable("BLJ_KompetensiPembelajaran");
        modelBuilder.Entity<Peperiksaan>().ToTable("BLJ_Peperiksaan");
        modelBuilder.Entity<PeraturanBisnes>().ToTable("BLJ_PeraturanBisnes");
        modelBuilder.Entity<PermohonanPembelajaran>().ToTable("BLJ_PermohonanPembelajaran");
        modelBuilder.Entity<ProgramPembelajaran>().ToTable("BLJ_ProgramPembelajaran");
        modelBuilder.Entity<RekodPembelajaran>().ToTable("BLJ_RekodPembelajaran");
        modelBuilder.Entity<RekodPeperiksaan>().ToTable("BLJ_RekodPeperiksaan");
        modelBuilder.Entity<RujKategoriDokumenSokongan>().ToTable("BLJ_RujKategoriDokumenSokongan");
        modelBuilder.Entity<RujPembelajaran>(entity =>
        {
            entity.ToTable("BLJ_RujPembelajaran");
            entity.HasKey(e => e.Kod); 
            entity.Ignore(e => e.Id); 
        });
        modelBuilder.Entity<RujKategoriPeperiksaan>().ToTable("BLJ_RujKategoriPeperiksaan");
        modelBuilder.Entity<RujKeputusanPeperiksaan>().ToTable("BLJ_RujKeputusanPeperiksaan");
        modelBuilder.Entity<RujStatusPermohonan>().ToTable("BLJ_RujStatusPermohonan");
        modelBuilder.Entity<SarananPembelajaran>().ToTable("BLJ_SarananPembelajaran");
        modelBuilder.Entity<StatusPeperiksaan>().ToTable("BLJ_StatusPeperiksaan");
        modelBuilder.Entity<StatusPermohonanPembelajaran>().ToTable("BLJ_StatusPermohonanPembelajaran");

    }

    
}
