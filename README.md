# Meetings MCP Backend

A team-isolated meeting archive built with .NET 10, ASP.NET Core, EF Core and PostgreSQL. It stores transcripts and user-provided summaries, with a monochrome Bootstrap dashboard, REST API and read-only MCP.

## Quick start

Requires Docker with Compose. From the repository root:

```sh
docker compose -f deploy/docker/docker-compose.yml up --build --detach
```

Alternatively, use `just up`, then open `http://localhost:8080`. `GET /health` checks availability. Migrations run automatically. Demo seeding creates six Russian-language meetings across Development and Product teams. PostgreSQL data persists in a Docker volume.

## Dashboard

The Russian-language Razor Pages dashboard uses local Bootstrap CSS and a minimal black-and-white layout, without a frontend build step. At `/`, search and filter the paginated archive; `/meetings/new` adds a protocol and opens its `/meetings/{id}` card with summary and transcript. Forms validate input and protect against CSRF. Team-key login creates a browser cookie session; logout ends it. This session does not authenticate REST or MCP requests.

## Authentication and endpoints

Open a meeting card and select «Редактировать» to update its subject, date, summary and transcript at `/meetings/{id}/edit`. Saving returns to the card with a confirmation. Only meetings owned by the signed-in team can be edited.

Send `Authorization: Bearer <key>` with every REST or MCP request.

| Demo team | Default key |
| --- | --- |
| Development | `alpha-local-development-key-001` |
| Product | `beta-local-development-key-002` |

| REST endpoint | Behavior |
| --- | --- |
| `POST /api/meetings` | Create a meeting; return `201` with its ID and Location |
| `GET /api/meetings` | Search using `query`, `from`, `to`, `skip`, `take` |
| `GET /api/meetings/{id}` | Return transcript and summary; inaccessible IDs return `404` |

Creation requires `subject`, `date` (`YYYY-MM-DD`), `transcript` and `summary`. Invalid input returns `400`; missing or invalid credentials return `401`. Search matches subject and transcript, ignores case, includes both date boundaries and returns up to 100 results per page. Team ownership comes from credentials.

Connect an MCP client to `http://localhost:8080/mcp` using Streamable HTTP and the same Bearer header. Tools: `search_meetings(query?, from?, to?, skip?, take?)` and `get_meeting_summary(id)`. Example REST requests are in `src/MeetingsMcp.Host/MeetingsMcp.Host.http`.

## Development

Open `MeetingsMcp.slnx` in Rider. `global.json` selects SDK 10. Run `just` to list commands; common recipes are `build`, `check`, `format`, `logs app`, `ps`, `down` and `migration-add Name`. Stopping with `just down` preserves database data.

Core contains entities, services and repository interfaces; Infra implements EF repositories, migrations and seeding; Host separates Razor Pages, API, MCP and authentication.

For local execution without Docker, configure `ConnectionStrings__Meetings` and `Teams__0__TeamId`, `Teams__0__Name`, `Teams__0__ApiKey`, then run `just run`. Docker settings live in `deploy/docker`. Override `ALPHA_API_KEY`, `BETA_API_KEY` and `POSTGRES_PASSWORD` for deployment; terminate HTTPS at a reverse proxy.
