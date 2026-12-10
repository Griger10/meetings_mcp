namespace MeetingsMcp.Core;

public class Meeting
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string Subject { get; set; } = "";
    public DateOnly Date { get; set; }
    public string Transcript { get; set; } = "";
    public string Summary { get; set; } = "";
}
