# OpenIddict Playground

A .NET 8 ASP.NET Core Web API acting as an **OAuth2/OIDC Authorization Server** using [OpenIddict 5.x](https://github.com/openiddict/openiddict-core).

## Features

- Authorization Code + PKCE flow
- SQL Server persistence via EF Core 8
- Swagger UI with interactive OAuth2 flow
- Auto-seeded test client (`postman-client`) and `api` scope on startup

## Project Structure

```
src/
└── AuthServer/
    ├── Controllers/
    │   ├── AuthorizationController.cs   # /connect/authorize + /connect/token
    │   └── ResourceController.cs        # GET /api/resource/userinfo (protected)
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Workers/
    │   └── SeedWorker.cs                # Seeds test client + scope at startup
    ├── Program.cs
    ├── appsettings.json
    └── appsettings.Development.json
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (or Docker: `docker run -e ACCEPT_EULA=Y -e SA_PASSWORD=YourStrong!Password -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest`)

## Getting Started

### 1. Update the connection string

Edit `src/AuthServer/appsettings.Development.json` with your SQL Server connection details.

### 2. Apply EF Core migrations

```bash
cd src/AuthServer

dotnet ef migrations add InitialCreate --output-dir Data/Migrations
dotnet ef database update
```

### 3. Run the server

```bash
dotnet run --project src/AuthServer
```

The server starts at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`

### 4. Open Swagger UI

Navigate to `https://localhost:7001/swagger`, click **Authorize**, and complete the PKCE flow with:

| Field | Value |
|---|---|
| Client ID | `postman-client` |
| Scopes | `openid profile email api` |
| Code challenge method | `S256` (auto-applied) |

## Test with Postman

1. Create a new request → **Authorization** tab → Type: **OAuth 2.0**
2. Grant Type: **Authorization Code (With PKCE)**
3. Auth URL: `https://localhost:7001/connect/authorize`
4. Token URL: `https://localhost:7001/connect/token`
5. Client ID: `postman-client`
6. Scope: `openid profile email api`
7. Click **Get New Access Token**

## Protected Endpoint

```
GET /api/resource/userinfo
Authorization: Bearer <access_token>
```

Returns:
```json
{ "subject": "test-user-id", "name": "Test User", "email": "test@example.com" }
```

## Production Notes

- Replace `AddDevelopmentEncryptionCertificate()` / `AddDevelopmentSigningCertificate()` with real certificates
- Replace the auto-approve authorization endpoint with a real login + consent page
- Use `ConsentTypes.Explicit` for proper user consent flows
- Do not use `TrustServerCertificate=True` in production connection strings
