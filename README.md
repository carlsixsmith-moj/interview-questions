# InterviewReview

A small .NET 10 solution used as a **code review exercise**. It models a trivial
ordering system across a Blazor front-end, a Web API, and a domain layer.

## Your task

Review the codebase as you would a colleague's pull request. We're interested in how you
reason about **architecture, security, observability, testing and maintainability** — not
in whether you can spot every single thing. Please note the issues you find, explain *why*
each matters, and describe how you would fix or prioritise them.

Feel free to run it, read it, and make notes directly or in a separate document.

## Solution layout

| Project | Description |
|---|---|
| `src/InterviewReview.Domain` | Entities, a domain service and data access |
| `src/InterviewReview.Api` | ASP.NET Core Web API (controllers) |
| `src/InterviewReview.Web` | Blazor **Interactive Server** front-end |
| `tests/InterviewReview.Tests` | xUnit tests |

## Running it

```bash
# Build
dotnet build InterviewReview.slnx

# API (http://localhost:5001)
dotnet run --project src/InterviewReview.Api --no-launch-profile

# Web (http://localhost:5002) — run in a second terminal
dotnet run --project src/InterviewReview.Web --no-launch-profile

# Tests
dotnet test InterviewReview.slnx
```

The app uses a local SQLite file (`interviewreview.db`) that is created and seeded on
startup, so no external database is required.

## Seeded logins

| Username | Password |
|---|---|
| `admin` | `Password123!` |
| `jbloggs` | `letmein` |

## What we're looking for

- How you structure your feedback and prioritise findings
- Depth of reasoning (the *why*, not just the *what*)
- Awareness across the full stack: domain design, API, UI, security, ops and tests
- Pragmatism — what would you fix first, and what's acceptable debt?
