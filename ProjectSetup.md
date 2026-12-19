# HireFlow Setup

## 1. Create the solution

Create the `HireFlow` solution targeting .NET 10.

## 2. Create the five projects

| Project | Project type | Responsibility |
| --- | --- | --- |
| `HireFlow.API` | ASP.NET Core Web API | API controllers |
| `HireFlow.MVC` | ASP.NET Core MVC | Razor views and user interface |
| `HireFlow.BLL` | Class Library | Business logic |
| `HireFlow.DAL` | Class Library | Data access |
| `HireFlow.Common` | Class Library | DTOs, enums, and shared models |

## 3. Install NuGet packages

Install version `9.0.17` of each package in the projects listed below.

| NuGet package | Project |
| --- | --- |
| `Microsoft.EntityFrameworkCore` | `HireFlow.DAL` |
| `Microsoft.EntityFrameworkCore.SqlServer` | `HireFlow.DAL` |
| `Microsoft.EntityFrameworkCore.Design` | `HireFlow.DAL` and `HireFlow.API` |
| `Microsoft.EntityFrameworkCore.Tools` | `HireFlow.DAL` (if using the Package Manager Console) |

## 4. Configure project references

In each project that requires references, right-click **Dependencies** and select **Add Project Reference**.

| Project | References |
| --- | --- |
| `HireFlow.API` | `HireFlow.BLL`, `HireFlow.DAL`, `HireFlow.Common` |
| `HireFlow.BLL` | `HireFlow.DAL`, `HireFlow.Common` |
| `HireFlow.DAL` | None |
| `HireFlow.MVC` | `HireFlow.Common` |
| `HireFlow.Common` | None |

## 5. Create the database context

Create `HireFlowDbContext.cs` in the `EF` folder of `HireFlow.DAL`.

## 6. Configure the connection string in User Secrets

Right-click `HireFlow.API`, select **Manage User Secrets**, and set `ConnectionStrings:DefaultConnection` in `secrets.json`.

## 7. Add an empty connection string to appsettings.json

In `HireFlow.API/appsettings.json`, add `DefaultConnection` under `ConnectionStrings` and leave its value empty.

## 8. Register the database context in Program.cs

In `HireFlow.API/Program.cs`, import `HireFlow.DAL.EF` and `Microsoft.EntityFrameworkCore`. Register `HireFlowDbContext` with `AddDbContext` and configure SQL Server to use `DefaultConnection`.

## 9. Configure the startup projects

In the `HireFlow` solution settings, select **Multiple startup projects**. Set `HireFlow.API` and `HireFlow.MVC` to **Start** and the class libraries to **None**.
