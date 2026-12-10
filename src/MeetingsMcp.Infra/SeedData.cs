using MeetingsMcp.Core;
using MeetingsMcp.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MeetingsMcp.Infra;

public static class SeedData
{
    public static async Task InitializeAsync(
        MeetingsDbContext db,
        ITeamRepository teamRepository,
        (int Id, string Name)[] teams,
        bool demo)
    {
        foreach (var team in teams)
        {
            var existingTeam = await teamRepository.GetByIdAsync(team.Id);
            if (existingTeam is null)
            {
                await teamRepository.AddAsync(new Team { Id = team.Id, Name = team.Name });
            }
            else if (demo && existingTeam.Name is "Alpha" or "Beta")
            {
                await db.Teams.Where(item => item.Id == team.Id)
                    .ExecuteUpdateAsync(update => update.SetProperty(item => item.Name, team.Name));
            }
        }

        if (!demo)
        {
            return;
        }

        for (var teamIndex = 0; teamIndex < teams.Length; teamIndex++)
        {
            var team = teams[teamIndex];
            var meetings = db.Meetings.IgnoreQueryFilters().Where(meeting => meeting.TeamId == team.Id);
            var examples = DemoMeetings.Create(team.Id, teamIndex);

            if (!await meetings.AnyAsync())
            {
                db.Meetings.AddRange(examples);
                continue;
            }

            for (var index = 0; index < examples.Length; index++)
            {
                var number = index + 1;
                var date = new DateOnly(2026, 12, number);
                var oldSummary = $"Agreed to test release {number} and review results next week.";
                var legacyNames = new[] { "Alpha", "Beta", team.Name };
                var subjects = legacyNames.Select(name => $"{name}: planning {number}").ToArray();
                var transcripts = legacyNames.Select(name =>
                    $"Team {name} discussed release {number}, testing and deadlines.").ToArray();
                var legacyMeeting = await meetings.SingleOrDefaultAsync(meeting =>
                    meeting.Date == date &&
                    subjects.Contains(meeting.Subject) &&
                    transcripts.Contains(meeting.Transcript) &&
                    meeting.Summary == oldSummary);

                if (legacyMeeting is not null)
                {
                    legacyMeeting.Subject = examples[index].Subject;
                    legacyMeeting.Transcript = examples[index].Transcript;
                    legacyMeeting.Summary = examples[index].Summary;
                }
            }
        }

        await db.SaveChangesAsync();
    }
}
