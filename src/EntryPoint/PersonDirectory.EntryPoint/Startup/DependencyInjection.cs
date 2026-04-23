using DiÆon.Aggregator;
using PersonDirectory.Core;
using PersonDirectory.EntryPoint.Filters;
using PersonDirectory.EntryPoint.Middleware;
using PersonDirectory.Infrastructure;

namespace PersonDirectory.EntryPoint.Startup;

public static class DependencyInjection
{

    public static IServiceCollection AddAppDomain(this IServiceCollection serviceCollection)
    {
        return serviceCollection.AggregateLifeTime(DomainAssembly.Reference);
    }

    public static IServiceCollection AddAppInfrastructure(this IServiceCollection serviceCollection,IConfiguration cfg)
    {
        serviceCollection.AggregateInfrastructureAssembly(cfg);
        return serviceCollection;
    }

    public static IServiceCollection AddAppWeb(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddControllers(o => o.Filters.Add<ValidateModelAttribute>());
        serviceCollection.AddEndpointsApiExplorer();
        serviceCollection.AddSwaggerGen(x=>x.EnableAnnotations());
        return serviceCollection;
    }

    public static WebApplication UseAppPipeline(this WebApplication app)
    {
        app.UseMiddleware<ErrorHandlingMiddleware>();
        app.UseMiddleware<RequestCultureMiddleware>();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseStaticFiles();
        app.MapControllers();
        return app;
    }
}
