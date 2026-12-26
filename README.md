# Clinic Management System

Clinic Management System is a full-stack demo for reviewing referrals, booking appointments, and coordinating provider availability. Patients can follow their own referrals and visits, while front-desk staff and providers can try scheduling workflows in a private workspace populated with fictional records.

**[Open the live demo](https://clinic-management-system-6phk.onrender.com/)** · [Demo walkthrough](docs/demo.md) · [Run locally](#quick-start-with-docker-compose)

![React](https://img.shields.io/badge/React-20232a?style=flat&logo=react&logoColor=61dafb)
![TypeScript](https://img.shields.io/badge/TypeScript-3178c6?style=flat&logo=typescript&logoColor=white)
![Vite](https://img.shields.io/badge/Vite-5a3cda?style=flat&logo=vite&logoColor=white)
![React Router](https://img.shields.io/badge/React%20Router-9b1c31?style=flat&logo=reactrouter&logoColor=white)
![TanStack Query](https://img.shields.io/badge/TanStack%20Query-b83a2d?style=flat)
![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-0e7490?style=flat&logo=tailwindcss&logoColor=white)

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core%2010-512bd4?style=flat&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-512bd4?style=flat)
![Azure SQL Database](https://img.shields.io/badge/Azure%20SQL-0078D4?style=flat)
![Auth0](https://img.shields.io/badge/Auth0-eb5424?style=flat&logo=auth0&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ed?style=flat&logo=docker&logoColor=white)
![NGINX](https://img.shields.io/badge/NGINX-007a36?style=flat&logo=nginx&logoColor=white)
![Render](https://img.shields.io/badge/Render-13181f?style=flat&logo=render&logoColor=white)

[![Bruno](https://img.shields.io/badge/Bruno-9d4b13?style=flat)](https://docs.usebruno.com/)
[![Postman](https://img.shields.io/badge/Postman-b5401b?style=flat&logo=postman&logoColor=white)](https://www.postman.com/)
![Playwright](https://img.shields.io/badge/Playwright-1d713b?style=flat)
![xUnit](https://img.shields.io/badge/xUnit-3e2675?style=flat)
![GitHub Actions](https://img.shields.io/badge/GitHub%20Actions-185ca8?style=flat&logo=githubactions&logoColor=white)

## Visual preview

Select an image to view it at full size. All records shown are fictional.

| Patient                                                                                                                                         | Front desk                                                                                                                         | Provider                                                                                                                           |
| ----------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| [![Patient portal showing upcoming and completed visits](docs/images/demo-patient-appointments.png)](docs/images/demo-patient-appointments.png) | [![Front-desk availability conflicts queue](docs/images/demo-front-desk-conflicts.png)](docs/images/demo-front-desk-conflicts.png) | [![Provider calendar showing a time-off conflict](docs/images/demo-provider-schedule.png)](docs/images/demo-provider-schedule.png) |

## Features and user roles

| Role           | What you can do                                                                                                                                                                                                                                  |
| -------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **Patient**    | Check the status of your own referrals, open the booked visit from a referral, and view upcoming appointments and appointment history.                                                                                                           |
| **Front desk** | Find patients and receiving clinics, submit and review referrals, update their status, and book from a referral or directly. Use the upcoming appointments and availability conflict queues to reschedule or cancel appointments when permitted. |
| **Provider**   | Review your schedule, mark or remove days off, see existing bookings that overlap time off, and mark eligible appointments complete.                                                                                                             |

### Isolated demo workspaces

1. Open the [live demo](https://clinic-management-system-6phk.onrender.com/) and sign in. Complete email verification if prompted.
2. Select **Create my workspace** to copy the fictional clinic, patient, referral, and appointment records into your own workspace.
3. Try booking or rescheduling a visit. Sign in with the same account later to return to your workspace.

Changes stay within the visitor's workspace. The API resolves the workspace from the authenticated account, and database relationships enforce workspace ownership. The visitor walkthrough focuses on scheduling. The [demo guide](docs/demo.md) shows how the same visit appears to each role.

The hosted demo runs on Render with Azure SQL Database. Loading your workspace can take around a minute while Azure SQL resumes after being idle. Use fictional records when trying the demo.

## Tech stack and architecture

| Layer                         | Implementation                                                                                                                                                                                                                                                           |
| ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| **Frontend**                  | React and TypeScript, built with Vite. React Router handles navigation, and TanStack Query manages API state and pagination.                                                                                                                                             |
| **Backend**                   | ASP.NET Core 10 Minimal APIs and EF Core. [HealthcareApp.slnx](HealthcareApp.slnx) groups the API, Application, Domain, Infrastructure, and integration-test projects.                                                                                                   |
| **Database**                  | SQL Server 2022 for local Compose development and Azure SQL Database for the hosted demo. EF Core migrations and SQL seed scripts live under `backend/`.                                                                                                                 |
| **Authentication and access** | Auth0 handles sign-in and issues access tokens. The API validates those tokens and checks application permissions, account links, and clinic membership as required.                                                                                                     |
| **Containers and delivery**   | [compose.yaml](compose.yaml) runs nginx, the API, a migration service, and SQL Server locally. [Dockerfile.render](Dockerfile.render) packages the React build and API in one image for Render. GitHub Actions runs frontend, backend, container, and dependency checks. |

```text
                          sign-in and access token
    React in browser <------------------------------> Auth0
           |                                            ^
           | /api requests with bearer token            | signing metadata
           v                                            | and UserInfo
    ASP.NET Core API -----------------------------------+
           |
           | EF Core queries and transactions
           v
    SQL Server (local) / Azure SQL Database (hosted)
```

Locally, nginx serves the frontend and forwards `/api` to ASP.NET Core. On Render, ASP.NET Core serves both the frontend and the API from the same origin. See [Architecture and project layout](docs/architecture.md) for project boundaries and the request lifecycle.

## Quick start with Docker Compose

### Prerequisites

- Git and PowerShell. The database login setup helper is a PowerShell script.
- Docker with Compose v2 and Linux containers on an x86-64 machine, such as Docker Desktop.
- An Auth0 tenant with a **Single Page Application** and a custom API. Enable **RBAC** and **Add Permissions in the Access Token** for the API. In the SPA settings, add `http://localhost:8080` to **Allowed Callback URLs**, **Allowed Logout URLs**, and **Allowed Web Origins**.

### 1. Clone and configure

```powershell
git clone https://github.com/benztranwot/clinic-management-system.git
Set-Location -LiteralPath 'clinic-management-system'
Copy-Item -LiteralPath .env.example -Destination .env
```

Open `.env` and fill in the following values from [.env.example](.env.example).

| Variable             | Value                                                                                     |
| -------------------- | ----------------------------------------------------------------------------------------- |
| `AUTH0_DOMAIN`       | Auth0 tenant domain without `https://` or a trailing slash.                               |
| `AUTH0_CLIENT_ID`    | Public client ID of your Auth0 SPA.                                                       |
| `AUTH0_AUDIENCE`     | Identifier of your custom Auth0 API.                                                      |
| `MSSQL_SA_PASSWORD`  | Unique local password for the SQL Server administrator used by migrations.                |
| `MSSQL_APP_PASSWORD` | A different unique local password for `clinic_app`, the restricted login used by the API. |

Use at least 12 characters for each SQL password. Keep `.env` out of Git and use the SPA's public settings without adding a client secret. The template also documents optional SQL Server edition, proxy, and visitor enrollment settings. See the [development setup](docs/setup.md#run-locally-with-docker-compose) for password quoting and Auth0 configuration details.

### 2. Initialize SQL Server and start the app

From the repository root, run each command in order and check that it succeeds before continuing. When the helper prompts for the application database password, enter the `MSSQL_APP_PASSWORD` value saved in `.env`.

```powershell
docker compose up -d --wait --wait-timeout 180 db
docker compose run --build --rm migrate
.\scripts\Initialize-DatabaseUser.ps1
docker compose up --build -d --wait --wait-timeout 180
docker compose ps -a
Invoke-RestMethod http://localhost:8080/api/health
```

Open **[http://localhost:8080](http://localhost:8080)**. The `migrate` service should finish with exit code `0`, and `/api/health` should return `{"status":"ok"}`. SQL Server and the API stay on the Compose network.

### 3. Load fictional records and sign in

For the local administrator walkthrough, run the demo and scale seeds. Then [link a demo administrator](docs/setup.md#link-a-demo-administrator) to give your development Auth0 account access to those records.

```powershell
docker compose exec -T db sh -c 'SQLCMDPASSWORD=$MSSQL_SA_PASSWORD /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -I -x -d HealthcareApp_Dev -i /seed/SeedDemoData.sql,/seed/SeedScaleData.sql'
```

To try **Create my workspace** locally, follow [visitor template setup](backend/database/WorkspaceIsolation.md#visitor-enrollment-and-rollout) and sign in with a verified development account without an existing account link. Run `docker compose down` when finished. The named SQL volume preserves local records and account links between sessions.

## Engineering highlights

- **Server-side pagination and search.** Filters run before paging. The referral queue shows 10 rows, clinic and patient directories show 16, and upcoming appointment and conflict queues show 14 per page. Search responses include the result count and whether another page is available.
- **Booking and conflict checks.** Availability and booking use the same scoped database context. The app accounts for provider hours, time off, and existing visits. A provider's time off can flag an existing booking for front-desk review.
- **Repeatable fictional datasets.** `SeedDemoData.sql` provides the Northside workflow examples. `SeedScaleData.sql` adds 250 patients, 300 referrals, and 1,000 appointments. Rerunning the seeds adds missing demo rows and preserves existing edits and account links.
- **Scale testing.** The backend scale test creates an isolated LocalDB database, verifies seed reruns and list/calendar behavior, and reports first request time, median, p95, and response bytes. These are local API measurements. The [scale testing guide](backend/database/ScaleTesting.md) contains the exact command and measurement limits.
- **CI and deployment checks.** [Frontend CI](.github/workflows/frontend-ci.yml) runs lint, type checking, builds, and Chromium tests with simulated API responses. [Backend CI](.github/workflows/backend-ci.yml) builds the solution and runs SQL-backed integration tests. [Docker build](.github/workflows/docker-build.yml) checks Compose images, nginx forwarding, and health route behavior. [Dependency audit](.github/workflows/dependency-audit.yml) checks npm and NuGet dependencies. Hosted smoke tests cover live sign-in, booking, rescheduling, and workspace isolation.

## Documentation index

| Reference                                                            | Contents                                                                   |
| -------------------------------------------------------------------- | -------------------------------------------------------------------------- |
| [Demo walkthrough](docs/demo.md)                                     | Private workspace enrollment, scheduling exercises, and role screenshots.  |
| [Architecture and project layout](docs/architecture.md)              | Backend layers, frontend organization, and workspace behavior.             |
| [API endpoints and pagination](docs/api.md)                          | Endpoint map, authentication rules, error responses, and paging contracts. |
| [Bruno API collection](bruno/README.md)                              | Runnable patient, booking, and referral requests with response checks.       |
| [Local setup and development checks](docs/setup.md)                  | Compose, Vite and LocalDB setup, administrator access, and test commands.  |
| [Deployment checks](docs/deployment.md)                              | Host configuration, health checks, security controls, and smoke tests.     |
| [Database setup](backend/database/README.md)                         | LocalDB migrations, connection configuration, and seeds.                   |
| [Database seeds and scale testing](backend/database/ScaleTesting.md) | Dataset contents, scale baseline, and interpreting results.                |
| [Auth0 setup](backend/database/Authentication.md)                    | Tenant configuration, scopes, account links, and email verification.       |
| [Workspace isolation](backend/database/WorkspaceIsolation.md)        | Visitor enrollment, data isolation, and template setup.                    |
| [Database and application security](backend/database/Security.md)    | SQL permissions, API protection, and deployment limits.                    |

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for the development and pull request workflow. Include the checks you ran and use synthetic records in bug reports and examples.

## License

This repository currently has no license file. Contact the repository owner for permission to reuse or redistribute the code.
