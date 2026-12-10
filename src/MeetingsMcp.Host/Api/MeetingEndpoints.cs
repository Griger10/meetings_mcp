using MeetingsMcp.Core;

namespace MeetingsMcp.Host.Api;

public static class MeetingEndpoints
{
    public static void MapMeetingEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/meetings").RequireAuthorization();
        api.MapPost("", CreateAsync);
        api.MapGet("", SearchAsync);
        api.MapGet("/{id:int}", GetAsync);
    }

    private static async Task<IResult> CreateAsync(
        CreateMeetingRequest request,
        IMeetingService service,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/meetings/{id}", new { id });
        }
        catch (MeetingValidationException exception)
        {
            return Results.ValidationProblem(exception.Errors);
        }
    }

    private static async Task<IResult> SearchAsync(
        IMeetingService service,
        CancellationToken cancellationToken,
        string? query = null,
        DateOnly? from = null,
        DateOnly? to = null,
        int skip = 0,
        int take = 50)
    {
        try
        {
            var meetings = await service.SearchAsync(query, from, to, skip, take, cancellationToken);
            return Results.Ok(meetings);
        }
        catch (MeetingValidationException exception)
        {
            return Results.ValidationProblem(exception.Errors);
        }
    }

    private static async Task<IResult> GetAsync(
        int id,
        IMeetingService service,
        CancellationToken cancellationToken)
    {
        var meeting = await service.GetAsync(id, cancellationToken);
        return meeting is null ? Results.NotFound() : Results.Ok(meeting);
    }
}
