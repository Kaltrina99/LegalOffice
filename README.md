# LegalOffice API

ASP.NET Core API for the LegalOffice application. The API uses SQL Server for
application data and LDAP for user authentication.

## Requirements

- .NET 6 SDK
- Network access to the configured SQL Server and LDAP servers

## Configuration

Supply environment-specific settings through ASP.NET Core configuration (for
example, environment variables). Do not commit credentials or deployment
endpoints to `appsettings.json`.

Required settings:

| Environment variable | Purpose |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `APISettings__SecretKey` | JWT signing key; at least 32 UTF-8 bytes |
| `APISettings__ValidAudience` | Expected JWT audience |
| `APISettings__ValidIssuer` | Expected JWT issuer |
| `ldap__Url` | LDAP server for KEDS users |
| `ldap__UrlKesco` | LDAP server for KESCO users |
| `ldap__SearchBase` | KEDS directory search base |
| `ldap__SearchBaseKesco` | KESCO directory search base |
| `ldap__SearchFilter` | LDAP user search filter; `{0}` is replaced by the username |

Set environment variables in the shell before starting the API. Keep production
values in the deployment platform's secret/configuration store.

## Run locally

From the repository root, restore and run the API:

```powershell
dotnet restore LegalOffice.sln
dotnet run --project LegalOfficeWeb_API
```

The Swagger UI is enabled only in the Development environment.
