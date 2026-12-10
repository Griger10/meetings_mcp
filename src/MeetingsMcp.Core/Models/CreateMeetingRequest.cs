using System.ComponentModel.DataAnnotations;

namespace MeetingsMcp.Core;

public record CreateMeetingRequest(
    [property: Required, StringLength(300)] string Subject,
    DateOnly Date,
    [property: Required, StringLength(1_000_000)] string Transcript,
    [property: Required, StringLength(100_000)] string Summary);
