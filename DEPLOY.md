# Running this API on a free host

The published front end (https://mostafaa963.github.io/todo-app/) needs this API somewhere
public. This is the free route that needs no card and no change of database engine.

## The host

[MonsterASP.NET](https://www.monsterasp.net/ASP.NET-Freehosting/) — free plan, checked December 2026:

| | Free plan |
| --- | --- |
| Price | $0, no credit card |
| Website | 1, 5 GB storage, 256 MB dedicated RAM |
| Database | 1 x 1 GB, SQL Server 2025 (MySQL or PostgreSQL instead if you prefer) |
| .NET | ASP.NET Core on .NET 11 / 10 / 9 / 8 |
| Address | free subdomain `*.runasp.net` |
| Deploy | GitHub (server runs `dotnet publish`), Visual Studio Web Deploy, FTP/SFTP |
| HTTPS | free Let's Encrypt certificate, activated on request through a support ticket |

Windows Server + IIS, so this project runs as it is: same SQL Server provider, same migrations.

## What this branch changes

`API/Program.cs` only:

- a CORS policy named `frontend`, because the front end is on another origin (GitHub Pages)
- `Database:MigrateOnStartup` — when true, applies the EF Core migrations at startup so a
  brand new database gets its schema without a manual `dotnet ef database update`
- removed the duplicated `app.UseExceptionHandler()` call

Nothing else: same endpoints, same CQRS/MediatR structure, same SQL Server provider.

## Steps

1. **Create the account** at https://www.monsterasp.net (email + password, no card).
2. **Create a website**: Control Panel → Websites → new website → .NET 10. Note its address,
   something like `https://yourname.runasp.net`.
3. **Create a database**: Control Panel → Databases → new MSSQL database. Open it and copy the
   connection string it gives you.
4. **Set the configuration** on the website (App settings / Environment variables):

   | Name | Value |
   | --- | --- |
   | `ConnectionStrings__DefaultConnection` | the connection string from step 3 |
   | `Database__MigrateOnStartup` | `true` (first deploy; migrations are idempotent) |
   | `Cors__AllowedOrigins__0` | `https://mostafaa963.github.io` (optional — with nothing set, any origin is allowed, which is fine for a public demo with no auth) |

5. **Deploy from GitHub**: website → Git deploy → repository URL
   `https://github.com/mostafaa963/RepoTODOs.git` → branch `main` → deployment type
   **Build .NET app** → project `API/API.csproj` → Enable → *Pull latest* → *Build & publish*.
6. **Turn on HTTPS**: if `https://yourname.runasp.net/swagger` does not answer, open a support
   ticket asking for the free Let's Encrypt certificate. This is required, not cosmetic: the
   front end is served over HTTPS and a browser blocks calls to a plain `http://` API
   (mixed content).
7. **Point the front end at it** once:
   `https://mostafaa963.github.io/todo-app/?api=https://yourname.runasp.net`
   The address is saved after the first load, so the plain link keeps working.

## Notes

- `API/appsettings.Development.json` holds a local SQL Server connection string. It is never
  read in Production, and environment variables win over any `appsettings` file.
- The 256 MB RAM of the free plan is enough for this API. It is not enough to also host
  SQL Server inside the same site, which is why the database is a separate managed one.
- Free-plan traffic is limited and there are no backups. For a portfolio demo that is fine;
  do not put anything you cannot lose in it.
