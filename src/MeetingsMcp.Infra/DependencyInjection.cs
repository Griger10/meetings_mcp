using MeetingsMcp.Core.Repositories;
using MeetingsMcp.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MeetingsMcp.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddMeetingsInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<MeetingsDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IMeetingRepository, MeetingRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        return services;
    }

    public static async Task InitializeMeetingsDatabaseAsync(
        this IServiceProvider services,
        (int Id, string Name)[] teams,
        bool seedDemoData)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MeetingsDbContext>();
        var teamRepository = scope.ServiceProvider.GetRequiredService<ITeamRepository>();

        await db.Database.MigrateAsync();
        await SeedData.InitializeAsync(db, teamRepository, teams, seedDemoData);
    }
}
