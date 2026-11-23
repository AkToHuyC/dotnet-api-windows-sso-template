using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TemplateDbContext = DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb.TemplateDbContext;

namespace DotnetApiWindowsSsoTemplate.Infrastructure.Persistence;

public static class DependencyInjection
{
    private const string TemplateDbConnectionKey = "TemplateDbConnection";

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var templateDbConnectionString = configuration.GetConnectionString(TemplateDbConnectionKey);
        var dsb = new NpgsqlDataSourceBuilder(templateDbConnectionString);
        dsb.EnableDynamicJson();
        var dataSource = dsb.Build();
        services.AddDbContext<TemplateDbContext>(options => options.UseNpgsql(dataSource));
        services.AddScoped<DatabaseInitializer>();
        
        return services;
    }
}
