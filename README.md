# GeoEnergy — Document Approval API

ASP.NET Core Web API for technical engineering document submission, review, versioning and audit history. SQL Server stores application data; attachments are stored on disk.

## Features

- Seeded Engineer and Manager accounts using ASP.NET Core Identity.
- JWT Bearer authentication and server-side role and ownership authorization.
- PDF and PNG/JPG/JPEG submission (maximum 50 MiB).
- Pending Approval, Approved and Rejected workflow; rejection requires remarks.
- Corrected-version resubmission, attachment preview/download, history and statistics.
- Title search, department and status filters; optimistic concurrency using SQL Server rowversion.

## Prerequisites

- .NET 10 SDK (`dotnet --list-sdks`).
- SQL Server (Developer or Express is suitable); a running instance and database creation permissions.
- Visual Studio with ASP.NET/web development workload, or VS Code with C# tooling (optional).
- SQL Server Management Studio (optional).
- Git and a modern browser for Swagger UI.

### NuGet dependencies

Restore the committed project files rather than installing arbitrary latest versions. The following are the dependencies used in the implementation; exact resolved versions are defined by the `.csproj` files.

| Project | Packages |
|---|---|
| API | Microsoft.AspNetCore.Authentication.JwtBearer, Microsoft.EntityFrameworkCore.Design, Microsoft.AspNetCore.OpenApi, Swashbuckle.AspNetCore |
| DAL | Microsoft.EntityFrameworkCore.SqlServer, Microsoft.AspNetCore.Identity.EntityFrameworkCore |
| BLL | Microsoft.Extensions.Identity.Core, Microsoft.Extensions.Options.ConfigurationExtensions, System.IdentityModel.Tokens.Jwt |

Use compatible EF Core and ASP.NET Core 10.0.x versions. The previously supplied API project used JwtBearer and EF Design 10.0.15, OpenApi 10.0.13 and Swashbuckle 10.0.1. Inspect the actual project files for any changes.

## Architecture

```text
DocumentApproval.API/    Controllers, middleware, DI, Swagger, document seeding
DocumentApproval.BLL/    DTOs, services, Result pattern, JWT and file storage
DocumentApproval.DAL/    Entities, EF configurations, DbContext, migrations, repositories
```

API references BLL and DAL; BLL references DAL. DAL does not reference BLL. Controllers delegate business logic to services; repositories encapsulate EF Core persistence. Expected business failures use Result/Result<T>; unexpected exceptions are handled by middleware.

## Setup

Open a terminal in the solution directory containing the three project folders.

```powershell
dotnet restore
dotnet build
```

Configure `DocumentApproval.API/appsettings.json`. Example local development settings (merge with existing settings):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=DocumentApprovalDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "SecretKey": "Replace-With-A-Unique-Local-Development-Key-At-Least-32-Bytes",
    "Issuer": "DocumentApproval.API",
    "Audience": "DocumentApproval.Angular",
    "ExpirationMinutes": 60
  },
  "DemoUsers": { "Password": "default123" },
  "SeedDemoUsers": true,
  "FileStorage": {
    "RootPath": "App_Data/Documents",
    "MaxFileSizeBytes": 52428800
  }
}
```

For SQL Express use `Server=.\\SQLEXPRESS` in JSON if that is your instance. For SQL authentication use the appropriate server, user and password. Do not commit real credentials or production signing keys. Development settings may override base settings; environment variables can override both. Use a unique strong signing key for each deployment. Changing it invalidates previously issued JWTs.

### Database migrations

Install the EF CLI if not already installed, selecting the same 10.0.x version as the EF packages (example below):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef --version
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project DocumentApproval.DAL --startup-project DocumentApproval.API
```

If the tool is already installed, use `dotnet tool update --global dotnet-ef --version 10.0.15` only if needed. Apply existing migrations; do not create another initial migration. Visual Studio Package Manager Console alternative: `Update-Database -Project DocumentApproval.DAL -StartupProject DocumentApproval.API` (requires EF Tools package).

### Demo data and files

Set `SeedDemoUsers` and `SeedDemoDocuments` to true in `appsettings.Development.json` for the first development run. The startup routine applies migrations and seeds users in Development. The revised document seeder populates an empty documents database and skips a nonempty one. It requires these files directly inside the API project's `SeedDocuments/` directory:

```text
seismic_report.pdf
structural_mapping.png
petrophysical_report.pdf
core_analysis.pdf
reservoir_study.pdf
pressure_analysis.pdf
monthly_well_log.pdf
production_flow.pdf
```

Ensure the files are included in the repository and copied to output/publish by the project configuration. If they are unavailable, disable `SeedDemoDocuments` and submit documents manually. After successful initial seeding, set `SeedDemoDocuments` to false. Keep user seeding enabled for local development if desired. Existing user passwords are not automatically reset by changing the seed password.

| Username | Password (default) | Role | Department |
|---|---|---|---|
| ahmed | default123 | Engineer | Exploration |
| sara | default123 | Engineer | Production |
| mona | default123 | Manager | Management |

Fresh sample data: eight documents, eight versions, thirteen history events; Ahmed 6 documents, Sara 2, Mona can see all 8. Counts change during testing.

### Start the API

```powershell
dotnet dev-certs https --trust
dotnet run --project DocumentApproval.API --launch-profile https
```

Use the HTTPS address printed by the console (for example `https://localhost:7001`). If the launch profile differs, select the actual profile in `Properties/launchSettings.json`. Open `<API origin>/swagger` in Development. Configure the frontend base URL to `<API origin>/api`. The Angular development origin `http://localhost:4200` must be permitted by the `AngularClient` CORS policy. Adjust allowed origins if using another port.

## API reference

All endpoints except login require a valid JWT. Use `Authorization: Bearer <accessToken>`; in Swagger authorize using the token alone when the scheme is HTTP bearer.

| Method | Path | Access | Success |
|---|---|---|---|
| POST | /api/auth/login | Anonymous | 200 |
| GET | /api/auth/me | Authenticated | 200 |
| GET | /api/documents | Both roles, scoped | 200 |
| GET | /api/documents/{id} | Owner or Manager | 200 |
| POST | /api/documents | Engineer | 201 |
| PATCH | /api/documents/{id}/review | Manager | 200 |
| POST | /api/documents/{id}/resubmit | Owner Engineer | 200 |
| GET | /api/documents/{id}/file | Owner or Manager | 200/206 |
| GET | /api/documents/{id}/history | Owner or Manager | 200 |
| GET | /api/documents/statistics | Both roles, scoped | 200 |

Login JSON: `{"username":"ahmed","password":"default123","rememberMe":true}`. Response contains accessToken, tokenType, expiresAt and user. Remember Me affects frontend cookie persistence, not JWT lifetime.

List query example: `/api/documents?search=core&status=PendingApproval&department=Exploration`. Departments: Exploration, Production, Drilling, Management.

Submit using multipart/form-data fields `title`, `description` (optional), `department`, `type`, `file`. Request type values: GeologicalReport, SeismicInterpretation, WellLog, DrillingProgram, MonthlyProductionReport. Response labels are human-readable (e.g. Geological Report, Pending Approval). Use returned GUIDs for subsequent calls.

Review JSON: `{"decision":"Rejected","remarks":"Please complete the permeability measurement."}` or `{"decision":"Approved","remarks":""}`. Only pending documents can be reviewed. Resubmit rejected documents using multipart fields `file` and optional `notes`. File query parameters: `version=1` to retrieve a historical version and `download=true` to request attachment download.

Expected errors: 400 validation, 401 missing/invalid authentication, 403 unauthorized role or ownership, 404 missing resource, 409 invalid workflow state or concurrency conflict. Unexpected errors return 500 with safe problem details. Framework-generated validation/authentication responses may differ in shape.

## Manual verification

1. Login as Ahmed, authorize Swagger, submit a PDF and retain its ID.
2. Login as Mona, replace the Swagger token, list pending documents and reject the new submission with remarks.
3. Login as Ahmed again, verify feedback and resubmit a corrected file.
4. Login as Mona, approve the corrected version.
5. Verify status, both file versions, four audit events and updated statistics.
6. Verify missing token returns 401, engineer review returns 403, cross-owner access is denied, and a repeated review returns 409.
7. Restart the API and verify database records and attachments remain.

## Storage and security

Keep `App_Data/Documents` writable and outside public static-file serving. Back up both SQL Server and attachment storage; neither alone is a complete backup. Do not commit runtime attachments, bin/obj, or real secrets. File signature validation is basic format checking, not malware scanning. Demo accounts and automatic startup migration/seeding are for development only. Use HTTPS, managed secrets, restricted CORS, production database migration procedures and appropriate upload scanning for deployment. No refresh-token or server-side JWT revocation workflow is assumed; logout clears the frontend session.

## Troubleshooting

- SQL connection failure: verify instance name, service, credentials and permissions.
- Missing seed file: verify API content root and SeedDocuments filenames; disable document seeding if necessary.
- 401: verify token expiry, issuer, audience and signing key; log in again.
- 403: verify role and document ownership.
- CORS or certificate failure: match Angular origin, trust development HTTPS certificate, and use the correct API URL.
- 409: reload the document before retrying; reviewed documents cannot be reviewed again until a valid resubmission.
- Missing attachment: verify storage directory and database/storage consistency.

## Verification note

This guide reflects the described implementation. Confirm exact package versions, launch profile, seed files and configuration against the committed solution before submission.
