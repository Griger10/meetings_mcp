using MeetingsMcp.Core;
using Microsoft.EntityFrameworkCore;

namespace MeetingsMcp.Infra;

public class MeetingsDbContext(DbContextOptions<MeetingsDbContext> options, ICurrentTeam team) : DbContext(options)
{
    public int CurrentTeamId => team.Id;
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Meeting> Meetings => Set<Meeting>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Team>().Property(x => x.Name).HasMaxLength(200).IsRequired();
        model.Entity<Team>().HasMany(x => x.Meetings).WithOne().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Meeting>().Property(x => x.Subject).HasMaxLength(300).IsRequired();
        model.Entity<Meeting>().Property(x => x.Transcript).IsRequired();
        model.Entity<Meeting>().Property(x => x.Summary).IsRequired();
        model.Entity<Meeting>().HasIndex(x => new { x.TeamId, x.Date, x.Id });
        model.Entity<Meeting>().HasQueryFilter(x => x.TeamId == CurrentTeamId);
    }
}
