using System.Security.Claims;
using MeetingsMcp.Core;

namespace MeetingsMcp.Host.Authentication;

public sealed class CurrentTeam(IHttpContextAccessor accessor) : ICurrentTeam
{
    public int Id => int.TryParse(accessor.HttpContext?.User.FindFirstValue("team_id"), out var id)
        ? id : throw new UnauthorizedAccessException("Authenticated team required.");
}
