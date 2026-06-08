# Employee Management API

A RESTful Web API built with **ASP.NET Core 8** and **Entity Framework Core** for managing employee records.

## Tech Stack
- .NET 8 / ASP.NET Core Web API
- Entity Framework Core (Code-First)
- SQL Server
- Swagger / OpenAPI

## Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/employees | Get all employees |
| GET | /api/employees/{id} | Get employee by ID |
| POST | /api/employees | Create a new employee |
| PUT | /api/employees/{id} | Update an employee |
| DELETE | /api/employees/{id} | Delete an employee |

## Getting Started

`ash
# Restore dependencies
dotnet restore

# Apply migrations
dotnet ef database update

# Run the API
dotnet run --project EmployeeManagement.Api
`

Navigate to https://localhost:5001/swagger to explore the API.