using MagicBox.Application.Abstractions;
using MagicBox.Infrastructure.Parsing;
using MagicBox.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MagicBox.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers EF Core + parsing services. Call from the API's Program.cs.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddDbContext<MagicBoxDbContext>(opt =>
            opt.UseSqlServer(config.GetConnectionString("MagicBox")));

        services.AddScoped<ITemplateParser, NpoiTemplateParser>();
        services.AddScoped<IOgReader, NpoiOgReader>();

        // TODO (Phase 2): register MappingResolver, ValidationEngine,
        // TransformEngine, OutputGenerator, JobRunner once implemented.

        return services;
    }
}
