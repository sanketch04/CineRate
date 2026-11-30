# CineRate
# 🎬 CineRate

CineRate is a movie review backend built with **ASP.NET Core** using **Clean Architecture**. It lets reviewers browse movies, rate them and write reviews through a RESTful API.

> ⚠️ Items marked `<!-- EDIT -->` depend on your actual code. Update or delete them before publishing.

---

## 📌 Table of Contents

- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Architecture](#-architecture)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Configuration](#-configuration)
- [API Endpoints](#-api-endpoints)
- [Roadmap](#-roadmap)
- [Author](#-author)

---

## ✨ Features

<!-- EDIT: keep only what is implemented -->
- Movie management (add, update, delete, list, view details)
- Rate movies and write reviews
- Average rating calculation per movie
- User registration and login with JWT authentication
- Role-based access (Admin / Reviewer)
- Search, filter and pagination
- Global exception handling and input validation
- Swagger / OpenAPI documentation

---

## 🛠 Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 8) <!-- EDIT: version --> |
| Language | C# |
| ORM | Entity Framework Core <!-- EDIT: add Dapper if used --> |
| Database | SQL Server <!-- EDIT --> |
| Auth | JWT Bearer <!-- EDIT --> |
| Docs | Swagger (Swashbuckle) |

---

## 🏗 Architecture

The solution follows **Clean Architecture**, so dependencies point inward toward the domain:

```
Api  →  Application  →  Domain
  ↘  Infrastructure  ↗
```

- **Domain**: core entities and business rules, with no external dependencies.
- **Application**: use cases, DTOs, interfaces and validation.
- **Infrastructure**: database context, repositories and external services.
- **Api**: controllers, middleware and app startup.

---

## 📁 Project Structure

```
CineRate/
├── CineRate.Api/              # Web API (controllers, Program.cs, middleware)
├── CineRate.Application/      # Business logic, DTOs, service interfaces
├── CineRate.Domain/           # Entities and domain models
├── CineRate.Infrastructure/   # EF Core, repositories, migrations
└── CineRate.sln
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download) <!-- EDIT: version -->
- [SQL Server](https://www.microsoft.com/sql-server) (or SQL Server Express / LocalDB)
- Visual Studio 2022 or VS Code

### Installation

```bash
# 1. Clone the repository
git clone https://github.com/sanketch04/CineRate.git
cd CineRate

# 2. Restore dependencies
dotnet restore

# 3. Update the connection string (see Configuration below)

# 4. Apply database migrations
dotnet ef database update --project CineRate.Infrastructure --startup-project CineRate.Api

# 5. Run the API
dotnet run --project CineRate.Api
```

Swagger UI will be available at `https://localhost:<port>/swagger`.

---

## ⚙️ Configuration

Edit `CineRate.Api/appsettings.json` (use User Secrets for sensitive values):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CineRateDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "your-secret-key-at-least-32-characters",
    "Issuer": "CineRate",
    "Audience": "CineRateUsers",
    "ExpiryMinutes": 60
  }
}
```

> 🔒 Never commit real secrets. Use `dotnet user-secrets` or environment variables.

---

## 📡 API Endpoints

<!-- EDIT: replace with your real routes -->

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and get JWT | No |
| GET | `/api/movies` | List all movies | No |
| GET | `/api/movies/{id}` | Get movie details | No |
| POST | `/api/movies` | Add a movie | Admin |
| PUT | `/api/movies/{id}` | Update a movie | Admin |
| DELETE | `/api/movies/{id}` | Delete a movie | Admin |
| POST | `/api/movies/{id}/reviews` | Add a review and rating | User |
| GET | `/api/movies/{id}/reviews` | Get reviews for a movie | No |

---

## 🗺 Roadmap

- [ ] Angular / React frontend
- [ ] Refresh tokens
- [ ] Unit and integration tests
- [ ] Docker support
- [ ] CI/CD with GitHub Actions

---

## 👤 Author

**Sanket Chounde**
Full Stack Developer (ASP.NET Core & Java)
GitHub: [@sanketch04](https://github.com/sanketch04)

---

⭐ If you found this project useful, consider giving it a star!
