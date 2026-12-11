using System.ComponentModel.DataAnnotations;

namespace MeetingsMcp.Core;

public record EditMeetingRequest(
    [property: StringLength(300)] string? Subject,
    DateOnly? Date,
    [property: StringLength(1_000_000)] string? Transcript,
    [property: StringLength(100_000)] string? Summary
);
