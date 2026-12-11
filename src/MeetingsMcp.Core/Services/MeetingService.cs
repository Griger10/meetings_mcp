using System.ComponentModel.DataAnnotations;
using MeetingsMcp.Core.Repositories;

namespace MeetingsMcp.Core.Services;

public sealed class MeetingService(IMeetingRepository repository, ICurrentTeam team) : IMeetingService
{
    public async Task<int> CreateAsync(CreateMeetingRequest request, CancellationToken ct = default)
    {
        Validate(request);

        var meeting = new Meeting
        {
            TeamId = team.Id,
            Subject = request.Subject.Trim(),
            Date = request.Date,
            Transcript = request.Transcript.Trim(),
            Summary = request.Summary.Trim()
        };

        return await repository.AddAsync(meeting, ct);
    }

    private static void Validate(CreateMeetingRequest request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, true);
        var errors = results
            .SelectMany(r => r.MemberNames.Select(n => (Name: n, Error: r.ErrorMessage!)))
            .GroupBy(x => x.Name)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Error).ToArray());
        if (request.Date == default)
        {
            errors[nameof(request.Date)] = ["Date is required."];
        }

        if (errors.Count > 0)
        {
            throw new MeetingValidationException(errors);
        }
    }

    public async Task<IReadOnlyList<MeetingListItem>> SearchAsync(
        string? query = null,
        DateOnly? from = null,
        DateOnly? to = null,
        int skip = 0,
        int take = 50,
        CancellationToken ct = default)
    {
        if (from > to || skip < 0 || take is < 1 or > 100 || query?.Length > 300)
        {
            throw new MeetingValidationException(new Dictionary<string, string[]>
            {
                ["search"] = ["Invalid date range, query or pagination (take: 1..100)."]
            });
        }

        return await repository.SearchAsync(team.Id, query, from, to, skip, take, ct);
    }

    public Task<Meeting?> GetAsync(int id, CancellationToken ct = default) =>
        repository.GetByIdAsync(team.Id, id, ct);

    public async Task<int> EditAsync(int id, EditMeetingRequest request, CancellationToken ct = default)
    {
        var protocol = await GetAsync(id, ct);
        if (protocol == null)
        {
            return -1;
        }

        var updated = new CreateMeetingRequest(
            request.Subject ?? protocol.Subject,
            request.Date ?? protocol.Date,
            request.Transcript ?? protocol.Transcript,
            request.Summary ?? protocol.Summary);
        Validate(updated);

        protocol.Subject = updated.Subject.Trim();
        protocol.Date = updated.Date;
        protocol.Transcript = updated.Transcript.Trim();
        protocol.Summary = updated.Summary.Trim();
        return await repository.EditAsync(protocol, ct);
    }
}
