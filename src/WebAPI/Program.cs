using dotnet_clean_architecture.Application;
using dotnet_clean_architecture.Infrastructure;
using dotnet_clean_architecture.Infrastructure.Persistence;
using dotnet_clean_architecture.WebAPI;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
{
    configuration
         .Enrich.FromLogContext()
         .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName)
         .Enrich.WithProperty("Application", context.HostingEnvironment.ApplicationName)
         .ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddWebApiServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Initialise and seed database
    using (var scope = app.Services.CreateScope())
    {
        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();
        await initialiser.InitialiseAsync();
        await initialiser.SeedAsync();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

/// <summary>
/// Make the implicit Program class public so test projects can access it
/// </summary>
public partial class Program { }