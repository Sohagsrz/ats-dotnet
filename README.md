# HireFlow (ATS .NET)

A full-stack **Applicant Tracking System (ATS)** built with **.NET 10**, **ASP.NET Core Web API**, **ASP.NET Core MVC**, **Entity Framework Core 9**, **SQL Server**, and **Tailwind CSS + DaisyUI**.

---

## Architecture (3-Layer + Shared & Tests)

| Project | Layer | Responsibility |
| --- | --- | --- |
| `HireFlow.MVC` | Presentation (Web UI) | Razor views, Tailwind + DaisyUI UI, Cookie auth, typed `HttpClient` API clients (`BearerTokenHandler`) |
| `HireFlow.API` | Presentation (REST API) | Controllers, ASP.NET Core Identity + JWT Bearer authentication, RBAC, OpenAPI |
| `HireFlow.BLL` | Business Logic | Services, AutoMapper profiles, validation, analytics, audit logging, AI wrapper |
| `HireFlow.DAL` | Data Access | `AppDbContext` (`IdentityDbContext<ApplicationUser>`), EF Core entities, migrations, seeders |
| `HireFlow.Common` | Shared | DTOs, enums, configuration models, validation attributes, utilities |
| `HireFlow.Tests` | Testing | xUnit + EF Core InMemory unit tests |

---

## Core Modules & RBAC Roles

- **Admin (`Admin`)**
  - Analytics dashboard with Pipeline Funnel chart (Chart.js) and CSV hiring report export
  - User & role management (create staff accounts, assign roles, activate/deactivate users)
  - Master data CRUD (`Departments`, `Skills`) and `SystemSettings` management
  - System-wide `AuditLogs` and shared `IAIService`
- **Recruiter (`Recruiter`)**
  - Job postings CRUD (draft, active, closed, archived) and required skills
  - Candidate pipeline management, filtering, and AI resume/skill-fit scoring
- **Hiring Manager (`HiringManager`)**
  - Interview scheduling/rescheduling with conflict checks
  - Candidate evaluations, hiring decisions, and job offer management
- **Applicant (`Applicant`)**
  - Candidate profile builder (projects, education, certifications, links, resume/photo upload)
  - Job board browsing, skill-gap check, application submission, offer response, and notifications

---

## Local Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js](https://nodejs.org/) (for Tailwind CSS build in `HireFlow.MVC`)
- SQL Server (local instance or Docker `mcr.microsoft.com/mssql/server:2022-latest` / `azure-sql-edge`)

### 1. Configure Database Connection
Set `ConnectionStrings:DefaultConnection` in `HireFlow.API` User Secrets:
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=AtsRecruter;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;" --project HireFlow.API
```

### 2. Install Frontend Assets & Restore
```bash
cd HireFlow.MVC && npm install && cd ..
dotnet restore
```

### 3. Build, Migrate & Run
`HireFlow.API` automatically runs `DbInitializer.Seed(app.Services)` on startup to apply pending migrations and seed roles, default settings, departments, skills, and initial accounts.

```bash
# Terminal 1 — API
dotnet run --project HireFlow.API --launch-profile https

# Terminal 2 — MVC
dotnet run --project HireFlow.MVC --launch-profile https
```

### 4. Run Tests
```bash
dotnet test
```

---

## Docker Deployment

Production `Dockerfile`s and `docker-compose.yml` are located in `deploy/`:
```bash
docker compose -f deploy/docker-compose.yml up -d --build
```
This starts `sqlserver`, `api` (`127.0.0.1:5174`), and `mvc` (`127.0.0.1:5025`) with persistent volumes for SQL Server data and uploaded files.
