# SecureNotes

Interview-ready **.NET 10** full-stack sample: JWT-secured personal notes with owner-only access.

## Why this project

Shows the skills hiring managers expect from a mid-level .NET full-stack engineer:

- Clean Architecture layering (Domain / Application / Infrastructure / Api / Web)
- ASP.NET Core Web API + JWT authentication
- BCrypt password hashing
- Owner-scoped CRUD (prevents IDOR)
- Centralized exception handling
- Blazor Server UI consuming the API
- Unit tests for auth and notes services

## Solution structure

```text
SecureNotes/
├── src/
│   ├── SecureNotes.Domain/          # Entities
│   ├── SecureNotes.Application/     # Use cases, DTOs, interfaces
│   ├── SecureNotes.Infrastructure/  # EF Core, JWT, BCrypt, repositories
│   ├── SecureNotes.Api/             # HTTP API + Swagger
│   └── SecureNotes.Web/             # Blazor UI
└── tests/
    └── SecureNotes.UnitTests/
```

## Features

- Register / login → JWT access token
- Create / read / update / delete notes
- Every notes query is filtered by authenticated `UserId`
- Input validation on API + UI
- Swagger UI for API exploration

## Prerequisites

- .NET 10 SDK

## Run locally

Open **two terminals**.

### 1) API

```bash
cd src/SecureNotes.Api
dotnet run --launch-profile https
```

- API: https://localhost:7200  
- Swagger: https://localhost:7200/swagger  

### 2) Web UI

```bash
cd src/SecureNotes.Web
dotnet run --launch-profile https
```

- UI: https://localhost:7201  

Then register a user and create notes.

## Tests

```bash
dotnet test
```

## Security notes (interview talking points)

1. **Passwords** are never stored in plain text (BCrypt).
2. **JWT** is validated for issuer, audience, signing key, and lifetime.
3. **Authorization** is required on `/api/notes/*`.
4. **Ownership checks** use `noteId + userId`; missing and foreign notes both return 404 (no IDOR leak).
5. **Errors** are mapped to safe HTTP responses; stack traces are hidden outside Development.
6. Dev JWT key lives in `appsettings.json` — replace for any shared/production use.

## API overview

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/register` | No | Create account |
| POST | `/api/auth/login` | No | Get JWT |
| GET | `/api/notes` | Yes | List my notes |
| GET | `/api/notes/{id}` | Yes | Get one owned note |
| POST | `/api/notes` | Yes | Create note |
| PUT | `/api/notes/{id}` | Yes | Update owned note |
| DELETE | `/api/notes/{id}` | Yes | Delete owned note |

## Demo script (2 minutes)

1. Open Swagger → register → copy token → Authorize.
2. Create a note → list notes.
3. Open the Blazor UI → login with same user → edit/delete.
4. Explain ownership filter in `NoteRepository.GetByIdForUserAsync`.
