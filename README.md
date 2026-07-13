# WhatsApp Cloud App (Blazor + ASP.NET Core)

A full-stack WhatsApp management platform built with:
- ASP.NET Core (Server)
- Blazor WebAssembly (Client)
- SignalR for real-time updates
- Entity Framework Core (SQL Server)
- WhatsApp Business Cloud API

This project supports messaging workflows, team conversations, contacts, templates, authentication flows, and chatbot/AI integrations.

## What This App Can Do

- Manage WhatsApp conversations and contacts
- Send template/authentication messages
- Real-time chat and notifications with SignalR
- Team and role-based workflows
- File upload and media handling
- API documentation with Swagger

## Solution Structure

- `Client/` Blazor WebAssembly front-end
- `Server/` ASP.NET Core API, SignalR hubs, business logic
- `Shared/` shared DTOs/models between Client and Server

## Requirements

- .NET SDK 9.0+
- SQL Server
- WhatsApp Business Cloud API app and phone number
- (Optional) Ollama running locally for AI features

## Quick Start

1. Restore dependencies:
   - `dotnet restore WhatsappCloudApp.sln`
2. Configure settings (see Configuration section below).
3. Apply EF Core migrations (if needed):
   - `dotnet ef database update --project Server`
4. Run the app:
   - `dotnet run --project Server`
5. Open browser:
   - `https://localhost:<port>`

## Configuration

### 1) JWT Secret

Set a strong value for `AppSettings:Token` in `Server/appsettings.json` or a local override file.

### 2) WhatsApp Cloud API (IMPORTANT)

Before using WhatsApp features, configure:
- Access Token
- WhatsApp Business Account ID
- Phone Number ID
- App Name
- API Version

Recommended: use `Server/appsettings.local.json` (already supported by `Program.cs`) and do not commit it.

Example:

```json
{
  "WhatsAppBusinessCloudApiConfiguration": {
    "WhatsAppBusinessPhoneNumberId": "YOUR_PHONE_NUMBER_ID",
    "WhatsAppBusinessAccountId": "YOUR_WABA_ID",
    "WhatsAppBusinessId": "YOUR_BUSINESS_ID",
    "AccessToken": "YOUR_PERMANENT_ACCESS_TOKEN",
    "AppName": "YOUR_APP_NAME",
    "Version": "v18.0"
  }
}
```

### 3) Webhook Setup (Meta Developer Dashboard)

1. Open your Meta app dashboard.
2. Add WhatsApp product.
3. Configure Webhook callback URL to your server endpoint.
4. Set Verify Token.
5. Subscribe to message events.
6. Add and verify your test/production phone number.

## Public GitHub Safety Checklist

If you plan to publish this repository publicly, do this first:

1. Remove or rotate any leaked secrets immediately (tokens, IDs, API keys).
2. Never commit real access tokens in source code.
3. Move secrets to `appsettings.local.json` or environment variables.
4. Add local secret files to `.gitignore`.
5. Regenerate Meta access tokens after cleanup.

## Notes About Current Code

Some WhatsApp values are currently hardcoded in service/config files. For production and public repositories, replace hardcoded secrets with configuration-based values loaded from local secrets or environment variables.

## API Docs

When running in development, Swagger UI is available from the server host.

## License

Add your preferred license file before public release.
