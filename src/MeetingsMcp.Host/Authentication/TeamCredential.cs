namespace MeetingsMcp.Host.Authentication;

public sealed class TeamCredential
{
    public int TeamId { get; set; }
    public string Name { get; set; } = "";
    public string ApiKey { get; set; } = "";
}
