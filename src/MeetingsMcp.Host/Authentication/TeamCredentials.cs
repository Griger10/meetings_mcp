using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MeetingsMcp.Host.Authentication;

public sealed class TeamCredentials(IConfiguration configuration)
{
    public TeamCredential? Find(string key)
    {
        var hash = Hash(key);
        return GetTeams().FirstOrDefault(team =>
            CryptographicOperations.FixedTimeEquals(hash, Hash(team.ApiKey)));
    }

    public ClaimsPrincipal CreatePrincipal(TeamCredential team, string scheme) => new(
        new ClaimsIdentity([
            new Claim("team_id", team.TeamId.ToString()),
            new Claim(ClaimTypes.Name, team.Name),
            new Claim("credential_stamp", Convert.ToHexString(Hash(team.ApiKey)))
        ], scheme));

    public bool IsCurrent(ClaimsPrincipal principal) => GetTeams().Any(team =>
        principal.FindFirstValue("team_id") == team.TeamId.ToString() &&
        principal.FindFirstValue("credential_stamp") == Convert.ToHexString(Hash(team.ApiKey)));

    private TeamCredential[] GetTeams() =>
        configuration.GetSection("Teams").Get<TeamCredential[]>() ?? [];

    private static byte[] Hash(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
}
