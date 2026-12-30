using Core.Application.Common.Interfaces;
using Core.Infra.Persistence;
using Core.Infra.Persistence.Repositories;
using Core.Infra.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddReconciliationInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("Reconcilia")
            ?? throw new InvalidOperationException("Connection string 'Reconcilia' is required.");
        services.AddDbContext<ReconciliaDbContext>(options => options.UseSqlServer(connection));
        services.AddScoped<IReconciliationRepository, ReconciliationRepository>();
        services.AddScoped<IReconciliationFileStore, ReconciliationFileStore>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
