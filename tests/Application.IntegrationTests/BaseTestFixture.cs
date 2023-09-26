using dotnet_clean_architecture.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Respawn;
using Respawn.Graph;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests;

[CollectionDefinition("Application.IntegrationTests")]
public class TestFixtureDefinition : ICollectionFixture<CustomWebApplicationFactory> { }

[Collection("Application.IntegrationTests")]
public abstract class BaseTestFixture : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private static IConfiguration? _configuration;
    private static Respawner? _checkpoint;
    private static IServiceScopeFactory? _scopeFactory;

    protected BaseTestFixture(CustomWebApplicationFactory factory)
    {
        _configuration = factory.Services.GetRequiredService<IConfiguration>();
        _scopeFactory = factory.Services.GetRequiredService<IServiceScopeFactory>();
        _checkpoint = Respawner.CreateAsync(_configuration.GetConnectionString("DefaultConnection"), new()
        {
            TablesToIgnore = new Table[] { "__EFMigrationsHistory" }
        })
        .GetAwaiter().GetResult();
    }

    public static async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
    {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();
        return await mediator.Send(request);
    }

    public static async Task SendAsync(IBaseRequest request)
    {
        using var scope = _scopeFactory.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();
        await mediator.Send(request);
    }

    public static async Task<TEntity?> FindAsync<TEntity>(params object[] keyValues)
        where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await context.FindAsync<TEntity>(keyValues);
    }

    public static async Task AddAsync<TEntity>(TEntity entity)
        where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Add(entity);
        await context.SaveChangesAsync();
    }

    public static async Task<int> CountAsync<TEntity>() where TEntity : class
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await context.Set<TEntity>().CountAsync();
    }

    public async Task InitializeAsync()
    {
        await _checkpoint.ResetAsync(_configuration.GetConnectionString("DefaultConnection"));
    }

    public async Task DisposeAsync()
    {
        await _checkpoint.ResetAsync(_configuration.GetConnectionString("DefaultConnection"));
    }
}
