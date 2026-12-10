using ModelContextProtocol.AspNetCore;

namespace MeetingsMcp.Host.Mcp;

public static class McpEndpoints
{
    public static IServiceCollection AddMeetingMcp(this IServiceCollection services)
    {
        services.AddMcpServer()
            .WithHttpTransport(options => options.SessionMode = HttpServerSessionMode.Stateless)
            .WithTools<MeetingTools>();
        return services;
    }

    public static void MapMeetingMcp(this WebApplication app)
    {
        app.MapMcp("/mcp").RequireAuthorization();
    }
}
