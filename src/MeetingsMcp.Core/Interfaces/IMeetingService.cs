namespace MeetingsMcp.Core;

public interface IMeetingService
{
    Task<int> CreateAsync(CreateMeetingRequest request, CancellationToken ct = default);

    Task<int> EditAsync(int id, EditMeetingRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<MeetingListItem>> SearchAsync(
        string? query = null,
        DateOnly? from = null,
        DateOnly? to = null,
        int skip = 0,
        int take = 50,
        CancellationToken ct = default);

    Task<Meeting?> GetAsync(int id, CancellationToken ct = default);
}
