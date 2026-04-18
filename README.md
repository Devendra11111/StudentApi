# 🎓 Student Management API

A production-ready **ASP.NET Core 8 Web API** built with **ADO.NET** (no Entity Framework),
clean layered architecture, JWT authentication, and SQL Server.

---

## 📁 Project Structure

```
StudentAPI/
├── Controllers/
│   ├── AuthController.cs        # Login endpoint → returns JWT
│   └── StudentController.cs     # CRUD + search (all secured)
├── Services/
│   ├── IStudentService.cs
│   └── StudentService.cs        # Business logic layer
├── Repositories/
│   ├── IStudentRepository.cs
│   └── StudentRepository.cs     # Pure ADO.NET (SqlConnection / SqlCommand)
├── Models/
│   ├── Student.cs
│   └── User.cs
├── DTOs/
│   ├── StudentDto.cs            # Request + response DTOs, pagination wrapper
│   └── LoginDto.cs
├── Helpers/
│   └── JwtHelper.cs             # Token generation
├── Middleware/
│   └── ExceptionMiddleware.cs   # Global error handler
├── Configuration/
│   ├── Database.sql             # Full DB setup + seed script
│   └── SampleRequests.md        # Example curl / JSON samples
├── appsettings.json
├── Program.cs                   # DI wiring, JWT config, Swagger
└── StudentAPI.csproj
```

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server 2016+ (or SQL Server Express / LocalDB)

### 1. Database
Run `Configuration/Database.sql` against your SQL Server instance. It will:
- Create the `StudentDB` database
- Create `Students` and `Users` tables with constraints
- Seed a default `admin / Admin@123` user
- Seed 5 sample students
- Create the `usp_GetStudentsByCourse` stored procedure
- Add performance indexes

### 2. Configuration
Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer":    "StudentAPI",
    "Audience":  "StudentAPIUsers",
    "ExpiryInMinutes": 60
  }
}
```

### 3. Run
```bash
cd StudentAPI
dotnet restore
dotnet run
```

Swagger UI opens at **https://localhost:{port}** (root `/`).

---

## 🔐 Authentication Flow

1. `POST /api/auth/login` with `{ "username": "admin", "password": "Admin@123" }`
2. Copy the `token` from the response
3. In Swagger: click **Authorize** → enter `Bearer <your-token>`
4. All `/api/student` endpoints are now unlocked

> Passwords are stored as **SHA-256** hex hashes. Replace with BCrypt in production.

---

## 📡 API Endpoints

| Method | Route                        | Description              | Auth |
|--------|------------------------------|--------------------------|------|
| POST   | `/api/auth/login`            | Authenticate → JWT       | ❌   |
| GET    | `/api/student`               | Get all (paginated)      | ✅   |
| GET    | `/api/student/{id}`          | Get by ID                | ✅   |
| POST   | `/api/student`               | Create new student       | ✅   |
| PUT    | `/api/student/{id}`          | Update student           | ✅   |
| DELETE | `/api/student/{id}`          | Delete student           | ✅   |
| GET    | `/api/student/search?course` | Search by course (SP)    | ✅   |

### Pagination
```
GET /api/student?page=2&pageSize=5
```

---

## 🏗 Architecture & Design Patterns

| Concern          | Layer / Class            | Notes                                          |
|------------------|--------------------------|------------------------------------------------|
| HTTP              | Controllers              | Thin — only route + delegate                  |
| Business logic    | Services                 | Validation, mapping, orchestration            |
| Data access       | Repositories             | ADO.NET only — `SqlConnection/Command/Reader` |
| Cross-cutting     | Middleware / JwtHelper   | Exception handling, token generation          |
| Contracts         | Interfaces               | `IStudentService`, `IStudentRepository`       |
| Transfer objects  | DTOs                     | Never expose domain models directly           |

### SOLID applied
- **S** — Each class has a single responsibility
- **O** — Services/repos are open for extension (interfaces)
- **L** — DTOs are substitutable within the service layer
- **I** — `IStudentRepository` is minimal; controllers depend on `IStudentService`
- **D** — All dependencies injected via constructor (no `new` inside classes)

---

## 🛡 Security

- JWT Bearer authentication (HS256)
- Parameterized ADO.NET queries → SQL injection safe
- Model validation attributes on all request DTOs
- Global exception middleware → no stack traces leaked

---

## 📦 NuGet Packages

| Package                                    | Purpose            |
|--------------------------------------------|--------------------|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT middleware |
| `Microsoft.IdentityModel.Tokens`           | Token validation   |
| `System.IdentityModel.Tokens.Jwt`          | JWT creation       |
| `Swashbuckle.AspNetCore`                   | Swagger / OpenAPI  |
| `Microsoft.Data.SqlClient`                 | SQL Server driver  |
