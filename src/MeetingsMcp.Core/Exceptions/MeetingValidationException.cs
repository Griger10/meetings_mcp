namespace MeetingsMcp.Core;

public sealed class MeetingValidationException(Dictionary<string, string[]> errors) : Exception("Invalid meeting input.")
{
    public Dictionary<string, string[]> Errors { get; } = errors;
}
