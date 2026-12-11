# Module 9 – Logging Using Serilog

## Audit & Error Logging for Student API

### Project Overview

This project demonstrates structured logging and exception handling in an ASP.NET Core Web API using Serilog. The application manages student records and records successful operations, missing records and unexpected exceptions.

Logs are written to both the console and daily rolling text files.

### Objectives

- Understand application logging in ASP.NET Core.
- Configure Serilog logging.
- Implement structured logging.
- Use ILogger through dependency injection.
- Record Information, Warning and Error logs.
- Implement exception handling.
- Store persistent daily log files.
- Test REST API endpoints using Swagger.

### Technologies Used

- C#
- .NET 10
- ASP.NET Core Web API
- Serilog
- Swagger
- Git
- GitHub

### NuGet Packages

- Serilog.AspNetCore
- Serilog.Sinks.Console
- Serilog.Sinks.File
- Swashbuckle.AspNetCore

### API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students | Retrieve all students |
| GET | /api/students/{id} | Retrieve a student by ID |
| POST | /api/students | Add a student |
| DELETE | /api/students/{id} | Delete a student |
| GET | /api/students/simulate-error | Demonstrate exception logging |

### Logging Levels

| Level | Description |
|---|---|
| Information | Successful student operations |
| Warning | Missing records or invalid inputs |
| Error | Unexpected exceptions |
| Fatal | Severe application failure |

### Structured Logging

The application uses named placeholders such as StudentId to preserve structured event properties instead of using string interpolation.

### Log File Configuration

Log file path: logs/student-api-.txt

Rolling interval: Daily

Example generated file: student-api-20261211.txt

Log files are generated automatically during application execution.

### Project Structure

| File | Description |
|---|---|
| Controllers/StudentsController.cs | API endpoints and logging |
| Models/Student.cs | Student data model |
| Program.cs | Serilog and application configuration |
| StudentLoggingAPI.csproj | Project dependencies |
| StudentLoggingAPI.http | Sample HTTP requests |
| appsettings.json | Application settings |
| README.md | Project documentation |
| .gitignore | Git exclusion rules |

### Execution Steps

1. Install the .NET 10 SDK.
2. Clone the repository.
3. Open the project directory in Command Prompt.
4. Execute `dotnet restore`.
5. Execute `dotnet build`.
6. Execute `set ASPNETCORE_ENVIRONMENT=Development`.
7. Execute `dotnet run --no-launch-profile --urls http://localhost:5000`.
8. Open http://localhost:5000/swagger.
9. Test the API endpoints.
10. Verify console logs and generated log files.

### Expected Test Results

| Scenario | HTTP Status | Log Level |
|---|---|---|
| Existing student | 200 OK | Information |
| Missing student | 404 Not Found | Warning |
| Simulated exception | 500 Internal Server Error | Error |

### Dependency Management

Swagger documentation is provided by Swashbuckle.AspNetCore. The default Microsoft.AspNetCore.OpenApi package is not required by this implementation.

### Limitations

The application uses in-memory student records and is intended for educational purposes. Data resets when the application restarts. The error simulation endpoint is restricted to the Development environment.

Generated log files are excluded from GitHub.

### Conclusion

This project demonstrates how Serilog improves application monitoring, debugging and maintainability through structured logging, persistent log files and exception tracking in ASP.NET Core Web API.

### Author

VIMALRAJ P
