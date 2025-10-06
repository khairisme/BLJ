using HR.Application.Interfaces;
using HR.Application.Services;
using HR.BLJ.API.Middleware;
using HR.BLJ.Application.Interfaces;

using HR.BLJ.Application.Services;

using Microsoft.Extensions.DependencyInjection;

namespace HR.BLJ.Application;

/// <summary>
/// Extension methods for setting up application services in an IServiceCollection
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Add application services to the specified IServiceCollection
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        
        services.AddScoped<IKeyCloakService, KeyCloakService>();

        // Add JwtService
        services.AddScoped<JwtService>();
        // Add remaining services
        services.AddScoped<IJadualPembelajaranService, JadualPembelajaranService>();
        services.AddScoped<IAgendaPembelajaranService, AgendaPembelajaranService>();
        services.AddScoped<IProgramPembelajaranService, ProgramPembelajaranService>();
        services.AddScoped<IKompetensiPembelajaranService, KompetensiPembelajaranService>();
        services.AddScoped<IDokumenSokonganService, DokumenSokonganService>();
        services.AddScoped<ICadangPembelajaranService, CadangPembelajaranService>();
        services.AddScoped<ILogPembelajaranService, LogPembelajaranService>();
        services.AddScoped<IRekodPeperiksaanService, RekodPeperiksaanService>();
        return services;
    }
}
