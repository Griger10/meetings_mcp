using MeetingsMcp.Core;
using MeetingsMcp.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeetingsMcp.Infra.Repositories;

public sealed class TeamRepository(MeetingsDbContext db) : ITeamRepository
{
    public Task<Team?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Teams.AsNoTracking().SingleOrDefaultAsync(team => team.Id == id, ct);

    public async Task AddAsync(Team team, CancellationToken ct = default)
    {
        db.Teams.Add(team);
        await db.SaveChangesAsync(ct);
    }
}
