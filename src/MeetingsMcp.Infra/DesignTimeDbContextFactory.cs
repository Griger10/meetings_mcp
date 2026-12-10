using MeetingsMcp.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MeetingsMcp.Infra;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MeetingsDbContext>
{
    public MeetingsDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<MeetingsDbContext>().UseNpgsql(
            Environment.GetEnvironmentVariable("ConnectionStrings__Meetings") ?? "Host=localhost;Database=meetings;Username=meetings").Options,
        new MigrationTeam());

    private sealed class MigrationTeam : ICurrentTeam
    {
        public int Id => 0;
    }
}
