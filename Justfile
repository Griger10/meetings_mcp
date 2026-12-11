set dotenv-load := true
set windows-shell := ["powershell.exe", "-NoLogo", "-NoProfile", "-Command"]

solution := "MeetingsMcp.slnx"
host := "src/MeetingsMcp.Host"
infra := "src/MeetingsMcp.Infra"
compose := "docker compose -f deploy/docker/docker-compose.yml"

default:
    @just --list

restore:
    dotnet restore {{solution}}

build configuration="Debug":
    dotnet build {{solution}} --configuration "{{configuration}}"

clean:
    dotnet clean {{solution}}

run:
    dotnet run --project {{host}}

watch:
    dotnet watch --project {{host}} run

format:
    dotnet format {{solution}}

format-check:
    dotnet format {{solution}} --verify-no-changes

check: build format-check migration-check

up:
    {{compose}} up --build --detach

up-attached:
    {{compose}} up --build

down:
    {{compose}} down

restart:
    {{compose}} restart

ps:
    {{compose}} ps

logs service="":
    {{compose}} logs --follow --tail 100 {{service}}

compose-check:
    {{compose}} config --quiet

migration-add name:
    dotnet ef migrations add "{{name}}" --project {{infra}}

migration-check:
    dotnet ef migrations has-pending-model-changes --project {{infra}}

migrate:
    dotnet ef database update --project {{infra}}

db-shell:
    {{compose}} exec db psql --username meetings --dbname meetings

mcp-inspector:
    npx.cmd @modelcontextprotocol/inspector
