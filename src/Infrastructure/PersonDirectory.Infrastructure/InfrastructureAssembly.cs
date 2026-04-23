using DiÆon.Aggregator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PersonDirectory.Core.UseCase.Ports.Driven.Storage;
using PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore;
using PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Seed;
using PersonDirectory.Infrastructure.Adapters.Driven.Storage;

namespace PersonDirectory.Infrastructure;

public static class InfrastructureAssembly
{
    public static readonly System.Reflection.Assembly Reference = typeof(InfrastructureAssembly).Assembly;

    public static IServiceCollection AggregateInfrastructureAssembly(this IServiceCollection serviceCollection,IConfiguration cfg)
    {
        serviceCollection.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("PersonDirectory"));
        serviceCollection.AggregateLifeTime(Reference);

        var imgRoot = cfg["Storage:ImagesRoot"]
                      ?? Path.Combine(AppContext.BaseDirectory, "wwwroot", "images");
        
        serviceCollection.AddSingleton<IImageStorage>(_ => new LocalImageStorage(imgRoot));

        serviceCollection.AddLocalization();

        MigrateAndSeedAsync(serviceCollection);
        return serviceCollection;
    }
    
    private static void MigrateAndSeedAsync(IServiceCollection serviceCollection)
    {
        using var scope = serviceCollection.BuildServiceProvider().CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        ctx.Database.EnsureCreated();
        DbSeeder.Seed(ctx);
    }
}

