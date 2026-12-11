using MeetingsMcp.Core;
using MeetingsMcp.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeetingsMcp.Infra.Repositories;

public sealed class MeetingRepository(MeetingsDbContext db) : IMeetingRepository
{
    public async Task<int> AddAsync(Meeting meeting, CancellationToken ct = default)
    {
        db.Meetings.Add(meeting);
        await db.SaveChangesAsync(ct);
        return meeting.Id;
    }

    public Task<Meeting?> GetByIdAsync(int teamId, int id, CancellationToken ct = default) =>
        db.Meetings.AsNoTracking().SingleOrDefaultAsync(meeting => meeting.TeamId == teamId && meeting.Id == id, ct);

    public async Task<IReadOnlyList<MeetingListItem>> SearchAsync(
        int teamId,
        string? query,
        DateOnly? from,
        DateOnly? to,
        int skip,
        int take,
        CancellationToken ct = default)
    {
        var meetings = db.Meetings.AsNoTracking().Where(meeting => meeting.TeamId == teamId);
        if (!string.IsNullOrWhiteSpace(query))
        {
            var pattern = "%" + query.Trim().Replace("!", "!!").Replace("%", "!%").Replace("_", "!_") + "%";
            meetings = meetings.Where(x =>
                EF.Functions.ILike(x.Subject, pattern, "!") ||
                EF.Functions.ILike(x.Transcript, pattern, "!"));
        }

        if (from.HasValue)
        {
            meetings = meetings.Where(x => x.Date >= from.Value);
        }

        if (to.HasValue)
        {
            meetings = meetings.Where(x => x.Date <= to.Value);
        }

        return await meetings
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .Skip(skip)
            .Take(take)
            .Select(x => new MeetingListItem(x.Id, x.Subject, x.Date))
            .ToListAsync(ct);
    }

    public async Task<int> EditAsync(Meeting meeting, CancellationToken ct = default)
    {
        var affected = await db.Meetings
            .Where(x => x.TeamId == meeting.TeamId && x.Id == meeting.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Subject, meeting.Subject)
                .SetProperty(x => x.Date, meeting.Date)
                .SetProperty(x => x.Transcript, meeting.Transcript)
                .SetProperty(x => x.Summary, meeting.Summary), ct);
        return affected == 0 ? -1 : meeting.Id;
    }
}
