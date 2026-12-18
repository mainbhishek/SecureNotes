# SecureNotes

**.NET 10** notes app with JWT auth, in-app notifications, demo email delivery, and **live anonymous retrospectives** (SignalR).

## Stack

- Clean Architecture: Domain / Application / Infrastructure / Api / Web
- ASP.NET Core Web API + EF Core SQLite
- JWT authentication + BCrypt password hashing
- Blazor Server UI
- SignalR hub for realtime retro boards

## Solution structure

```text
SecureNotes/
├── src/
│   ├── SecureNotes.Domain/
│   ├── SecureNotes.Application/
│   ├── SecureNotes.Infrastructure/
│   ├── SecureNotes.Api/          # REST + Swagger + SignalR
│   └── SecureNotes.Web/          # Blazor UI
└── tests/
    └── SecureNotes.UnitTests/
```

## Features

### Notes
- Register / login (JWT)
- Create, edit, delete notes
- Pin, archive, tags, search
- Reminders → in-app notification + demo email when due

### Notifications
- Inbox at `/notifications`
- Unread badge in the header
- Mark one / mark all as read
- Demo emails saved under API `App_Data/emails` (no SMTP)

### Live retrospectives
- Create a board and share a join code
- Columns: Went well / Improve / Action items
- Anonymous cards (author names hidden)
- Drag-and-drop between columns
- One like or dislike per user per card
- Realtime updates via SignalR (`/hubs/retro`)
- Owner can lock the board when the meeting ends

## Prerequisites

- .NET 10 SDK

## Run locally

### 1) API

```bash
cd src/SecureNotes.Api
dotnet run --launch-profile http
```

| | URL |
|---|---|
| API | http://localhost:5200 |
| Swagger | http://localhost:5200/swagger |
| Hub | http://localhost:5200/hubs/retro |

### 2) Web UI

```bash
cd src/SecureNotes.Web
dotnet run --launch-profile https
```

- UI: https://localhost:7201

> After schema changes, delete `securenotes.db` next to the API so `EnsureCreated` rebuilds tables. Then register again (old JWTs will not match a wiped DB).

## Tests

```bash
dotnet test
```

## Security

- Passwords hashed with BCrypt (never stored plain text)
- JWT validated for issuer, audience, signing key, and lifetime
- Notes / notifications / retros / SignalR require authorization
- Note access is owner-scoped (`noteId` + `userId`); missing and foreign notes both return 404
- SignalR accepts JWT via `access_token` query string
