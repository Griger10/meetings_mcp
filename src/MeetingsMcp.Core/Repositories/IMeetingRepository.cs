namespace MeetingsMcp.Core.Repositories;

public interface IMeetingRepository
{
    Task<int> AddAsync(Meeting meeting, CancellationToken ct = default);

    Task<int> EditAsync(Meeting meeting, CancellationToken ct = default);

    Task<Meeting?> GetByIdAsync(int teamId, int id, CancellationToken ct = default);

    Task<IReadOnlyList<MeetingListItem>> SearchAsync(
        int teamId,
        string? query,
        DateOnly? from,
        DateOnly? to,
        int skip,
        int take,
        CancellationToken ct = default);
}
