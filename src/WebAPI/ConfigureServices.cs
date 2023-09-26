using dotnet_clean_architecture.Application.Common.Interfaces;
using dotnet_clean_architecture.Infrastructure.Persistence;
using dotnet_clean_architecture.WebAPI.Services;

namespace dotnet_clean_architecture.WebAPI;

public static class ConfigureServices
{
    public static IServiceCollection AddWebApiServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.AddSingleton<ICurrentUserService, CurrentUserService>();

        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        services.AddControllers();

        services.AddAuthorization(options =>
            options.AddPolicy("CanPurge", policy => policy.RequireRole("Administrator")));

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}
