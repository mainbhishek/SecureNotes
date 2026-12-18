# SecureNotes

Interview-ready **.NET 10** full-stack sample: JWT-secured personal notes **plus live team retrospectives**.

## Why this project

Shows the skills hiring managers expect from a mid-level .NET full-stack engineer:

- Clean Architecture layering (Domain / Application / Infrastructure / Api / Web)
- ASP.NET Core Web API + JWT authentication
- BCrypt password hashing
- Owner-scoped CRUD (prevents IDOR)
- In-app notifications + demo email files (no SMTP required)
- **SignalR realtime retrospective boards** for team meetings
- Blazor Server UI consuming the API
- Unit tests for auth and notes services

## Solution structure

```text
SecureNotes/
├── src/
│   ├── SecureNotes.Domain/          # Entities
│   ├── SecureNotes.Application/     # Use cases, DTOs, interfaces
│   ├── SecureNotes.Infrastructure/  # EF Core, JWT, BCrypt, email, repositories
│   ├── SecureNotes.Api/             # HTTP API + Swagger + SignalR hub
│   └── SecureNotes.Web/             # Blazor UI
└── tests/
    └── SecureNotes.UnitTests/
```

## Features

### Notes (notes-app style)
- Register / login → JWT access token
- Create / read / update / delete notes
- Pin, archive, tags, search
- Reminders → in-app notification + demo email when due
- Note create/update also writes a demo email under `App_Data/emails`

### Notifications
- Inbox at `/notifications`
- Unread badge in the header
- Mark one / mark all read

### Live retrospectives
- Create a board → share a 6-character join code
- Columns: Went well / Improve / Action items
- Realtime add, vote, move, delete via SignalR (`/hubs/retro`)
- Owner can lock the board when the meeting ends
- Creating a board also sends a demo email with the join code

## Prerequisites

- .NET 10 SDK

## Run locally

Open **two terminals**.

### 1) API

```bash
cd src/SecureNotes.Api
dotnet run --launch-profile http
```

- API: http://localhost:5200  
- Swagger: http://localhost:5200/swagger  
- Hub: http://localhost:5200/hubs/retro  
- Demo emails: `src/SecureNotes.Api/bin/.../App_Data/emails`

### 2) Web UI

```bash
cd src/SecureNotes.Web
dotnet run --launch-profile https
```

- UI: https://localhost:7201  

Then register, create notes with reminders, open **Retros**, and join the same board from two browsers to see live updates.

> After schema changes, delete `securenotes.db` next to the API so `EnsureCreated` rebuilds tables.

## Tests

```bash
dotnet test
```

## Security notes (interview talking points)

1. **Passwords** are never stored in plain text (BCrypt).
2. **JWT** is validated for issuer, audience, signing key, and lifetime.
3. **Authorization** is required on notes, notifications, retros, and the SignalR hub.
4. **Ownership checks** use `noteId + userId`; missing and foreign notes both return 404 (no IDOR leak).
5. **SignalR** accepts JWT via `access_token` query string for hub connections.
6. **Errors** are mapped to safe HTTP responses; stack traces are hidden outside Development.

## Demo script (2 minutes)

1. Register → create a pinned note with a near-term reminder → open Alerts.
2. Check `App_Data/emails` for the matching HTML “email”.
3. Create a retro board → copy join code → open `/retros/{code}` in two windows → add/vote cards live.
4. Lock the board as owner.