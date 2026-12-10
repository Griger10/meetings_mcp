namespace MeetingsMcp.Core.Repositories;

public interface ITeamRepository
{
    Task<Team?> GetByIdAsync(int id, CancellationToken ct = default);

    Task AddAsync(Team team, CancellationToken ct = default);
}
