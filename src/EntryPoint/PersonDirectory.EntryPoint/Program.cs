using PersonDirectory.EntryPoint.Startup;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAppDomain()
    .AddAppInfrastructure(builder.Configuration)
    .AddAppWeb();

var app = builder.Build();
app.UseAppPipeline();
app.Run();
