using HR.BLJ.Core.Interfaces;
using HR.BLJ.Infrastructure.Data;
using HR.BLJ.Infrastructure.Data.EntityFramework;
using HR.BLJ.Infrastructure.Interfaces;
using HR.BLJ.Infrastructure.Repositories;
using HR.BLJ.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HR.BLJ.Infrastructure;

/// <summary>
/// Extension methods for setting up infrastructure services in an IServiceCollection
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Add infrastructure services to the specified IServiceCollection using the default implementation (Dapper)
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // By default, use Dapper implementation
        return services.AddDapperInfrastructure(configuration);
    }
    
    /// <summary>
    /// Add infrastructure services using Dapper implementation
    /// </summary>
    public static IServiceCollection AddDapperInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register database connection
        services.AddSingleton<IDatabaseConnection, DatabaseConnection>();
        
       

        // Repository and UnitOfWork registrations are sufficient for the infrastructure layer
        return services;
    }
    
    /// <summary>
    /// Add infrastructure services using Entity Framework Core implementation
    /// </summary>
    public static IServiceCollection AddEntityFrameworkInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register DbContext
        services.AddDbContext<HRDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("BLJConnection"),
                b => b.MigrationsAssembly(typeof(HRDbContext).Assembly.FullName)));
        
        // Register repositories
        //services.AddScoped<IEmployeeRepository, EfEmployeeRepository>();
        
       

        // Repository and UnitOfWork registrations are sufficient for the infrastructure layer

        

        // Register unit of work
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<EfUnitOfWork>();
        services.AddScoped<IFileUploadService, FileUploadService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        return services;
    }

   
}
