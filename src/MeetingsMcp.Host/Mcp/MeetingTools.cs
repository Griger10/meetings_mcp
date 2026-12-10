using System.ComponentModel;
using MeetingsMcp.Core;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace MeetingsMcp.Host.Mcp;

[McpServerToolType]
public sealed class MeetingTools
{
    [McpServerTool(Name = "search_meetings", ReadOnly = true)]
    [Description("Search this team's meeting subjects and transcripts. Dates are inclusive, ISO YYYY-MM-DD. Maximum 100 results per page.")]
    public static async Task<IReadOnlyList<MeetingListItem>> Search(
        IMeetingService service,
        string? query = null,
        DateOnly? from = null,
        DateOnly? to = null,
        int skip = 0,
        int take = 50,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await service.SearchAsync(query, from, to, skip, take, cancellationToken);
        }
        catch (MeetingValidationException ex)
        {
            throw new McpException(string.Join(" ", ex.Errors.Values.SelectMany(x => x)));
        }
    }

    [McpServerTool(Name = "get_meeting_summary", ReadOnly = true)]
    [Description("Return the summary text of a meeting owned by the authenticated team.")]
    public static async Task<string> Summary(IMeetingService service, int id, CancellationToken cancellationToken = default)
    {
        var meeting = await service.GetAsync(id, cancellationToken);
        return meeting?.Summary ?? throw new McpException("Meeting not found.");
    }
}

