# ExampleApp

A .NET Web API application created with .NET 9.0.

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or later

## Getting Started

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

## API Endpoints

### Authentication
- `POST /api/login/login` - User login (returns token)
- `POST /api/login/register` - Register new user
- `POST /api/login/logout` - Logout user
- `GET /api/login/me` - Get current user info
- `POST /api/login/change-password` - Change user password

### Other Endpoints
- `GET /` - Returns "Hello, World!"
- `GET /weatherforecast` - Returns sample weather forecast data

## Project Structure

- `Program.cs` - Main application entry point with API endpoints
- `Controllers/` - API controllers
  - `LoginController.cs` - Authentication endpoints
- `Models/` - Data models
  - `User.cs` - User entity
- `Services/` - Business logic
  - `UserService.cs` - User management service
- `Data/` - Database context
  - `AppDbContext.cs` - Entity Framework DbContext
- `ExampleApp.csproj` - Project configuration file
- `Properties/launchSettings.json` - Launch configuration
- `appsettings.json` - Application configuration
- `app.db` - SQLite database file (created on first run)

## Database

This project uses SQLite with Entity Framework Core. The database is automatically created on first run.

### User Table Schema
- `Id` - Primary key
- `Username` - Unique username
- `PasswordHash` - BCrypt hashed password
- `Email` - Unique email address
- `CreatedAt` - Account creation timestamp
- `LastLoginAt` - Last login timestamp
- `IsActive` - Account status

## Development

This project is set up with:
- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core 9.0 with SQLite
- BCrypt.Net for password hashing
- Swagger/OpenAPI documentation
- C# Dev Kit extension for VS Code

### Debugging

Press `F5` in VS Code to start debugging the application. The browser will automatically open to the Swagger UI.
