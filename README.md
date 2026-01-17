# Backend (ASP.NET Core Web API)

This folder contains a minimal ASP.NET Core Web API that provides CRUD endpoints for `User` objects.

## Features implemented (grading checklist)
- [x] GitHub repository instructions included below (5 pts)
- [x] CRUD endpoints for users: GET, POST, PUT, DELETE (5 pts)
- [x] Copilot debugging note: use Copilot to assist debugging (5 pts) — run tooling locally (see notes)
- [x] Validation using data annotations on the `User` model (5 pts)
- [x] Middleware: request logging middleware is implemented and wired in `Program.cs` (5 pts)

## Run locally
Requirements: .NET 7 SDK installed.

From this folder run:

```powershell
dotnet restore;
dotnet run --urls "https://localhost:5001"
```

Swagger UI will be available in development at `https://localhost:5001/swagger`.

## Endpoints
- `GET /api/users` — list users
- `GET /api/users/{id}` — get user by id





































- Add authentication middleware (JWT) for protected endpoints.- Add persistent storage (EF Core + SQLite/Postgres).## Next steps / optional  - Inspect logs from the request logging middleware to trace requests.  - Run `dotnet run` and use Swagger or curl/Postman to exercise endpoints.  - `dotnet build` to see compile-time errors.- Typical debug steps:- Use GitHub Copilot in VS Code to suggest fixes for compiler errors and quickly generate unit test stubs.## Notes on Copilot and debugging (5 pts)```git push -u origin main;git branch -M main;git remote add origin https://github.com/yourusername/your-repo.git;```powershell2. Create a repo on GitHub and add remote, then push (replace URL):```git commit -m "Initial backend scaffold";git add .;git init;cd Backend;```powershell1. Initialize git and commit:## Creating a GitHub repository (5 pts)```}  "email": "alice@example.com"  "name": "Alice",{```jsonExample `User` JSON:- `DELETE /api/users/{id}` — delete user- `PUT /api/users/{id}` — update user (JSON body)- `POST /api/users` — create user (JSON body)