using MeetingsMcp.Core;
using MeetingsMcp.Core.Services;
using MeetingsMcp.Host.Api;
using MeetingsMcp.Host.Authentication;
using MeetingsMcp.Host.Mcp;
using MeetingsMcp.Infra;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
var teams = builder.Configuration.GetSection("Teams").Get<TeamCredential[]>() ?? [];

var hasInvalidTeam = teams.Any(team =>
    team.TeamId <= 0 ||
    string.IsNullOrWhiteSpace(team.Name) ||
    string.IsNullOrWhiteSpace(team.ApiKey) ||
    team.ApiKey.Length < 24);
var hasDuplicateIds = teams.Select(team => team.TeamId).Distinct().Count() != teams.Length;
var hasDuplicateKeys = teams.Select(team => team.ApiKey).Distinct().Count() != teams.Length;

if (teams.Length == 0 || hasInvalidTeam || hasDuplicateIds || hasDuplicateKeys)
{
    throw new InvalidOperationException(
        "Configure Teams with unique positive TeamId, Name and unique ApiKey (24+ characters).");
}

var connectionString = builder.Configuration.GetConnectionString("Meetings")
    ?? throw new InvalidOperationException("ConnectionStrings:Meetings is required.");

builder.Services
    .AddAuthentication("TeamKey")
    .AddCookie("Dashboard", options =>
    {
        options.LoginPath = "/Login";
        options.Cookie.Name = "Meetings.Dashboard";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events.OnValidatePrincipal = context =>
        {
            var credentials = context.HttpContext.RequestServices.GetRequiredService<TeamCredentials>();
            if (context.Principal is null || !credentials.IsCurrent(context.Principal))
            {
                context.RejectPrincipal();
            }
            return Task.CompletedTask;
        };
    })
    .AddScheme<AuthenticationSchemeOptions, TeamAuthentication>("TeamKey", _ => { });
builder.Services.AddSingleton<TeamCredentials>();
builder.Services.AddAuthorization(options => options.AddPolicy("Dashboard", policy =>
    policy.AddAuthenticationSchemes("Dashboard").RequireAuthenticatedUser()));
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/", "Dashboard");
    options.Conventions.AllowAnonymousToPage("/Login");
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTeam, CurrentTeam>();
builder.Services.AddScoped<IMeetingService, MeetingService>();
builder.Services.AddMeetingsInfrastructure(connectionString);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddMeetingMcp();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

await app.Services.InitializeMeetingsDatabaseAsync(
    teams.Select(team => (team.TeamId, team.Name)).ToArray(),
    builder.Configuration.GetValue<bool>("SeedDemoData"));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().RequireAuthorization();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapMeetingEndpoints();
app.MapMeetingMcp();
app.MapRazorPages();

app.Run();

public partial class Program;
