# OperationsTaskManagementApi

OperationsTaskManagementApi is a layered ASP.NET Core Web API for managing internal operational tasks inside a company. It helps teams create tasks, assign them to users, track status and priority, add comments, and manage work in a structured way instead of relying on scattered chats or spreadsheets.

## Purpose

This project was built to simulate a realistic internal backend system used by operations teams and managers. The goal was to practice and demonstrate core .NET backend concepts in a business-oriented project rather than a generic CRUD demo.It was built during my focused upskilling period after leaving DGA. I wanted to create a realistic internal system that solves a real problem I saw in previous work — teams losing track of tasks when everything lives in chats, emails, or spreadsheets. Instead of a generic todo app, I built a full task management backend that operations and support teams can actually use.
## Main Features

- User registration and login
- JWT authentication
- Role-based authorization
- Create and manage tasks
- Assign tasks to users
- Update task status and priority
- Add comments to tasks
- View task comments
- Filter, search, and paginate tasks
- Global exception handling middleware
- Logging
- Swagger/OpenAPI support

## Technologies Used

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server / LocalDB
- JWT Bearer Authentication
- Swagger / OpenAPI

## Architecture

The project uses a clean layered structure:

- **Controllers** for HTTP endpoints
- **Services** for business logic
- **DTOs** for request/response models
- **Entities** for domain and database models
- **Data/AppDbContext** for EF Core database access
- **Middleware** for centralized exception handling

## Project Structure

- Controllers
- Services
  - Interfaces
  - Implementations
- DTOs
  - Auth
  - Users
  - Tasks
  - Comments
- Entities
  - Enums
- Data
- Middleware
- Helpers

## Authentication and Authorization

The API uses JWT tokens for authentication. After login or registration, the API returns a token that can be used to access protected endpoints.

Role-based authorization is used for selected operations such as:
- viewing all users
- assigning tasks
- changing task priority

## Task Workflow

A logged-in user can create a task.  
The creator is derived from the authenticated user’s JWT claims.  
Tasks can later be assigned to users, updated by status and priority, and discussed through comments.

## Filtering and Pagination

Tasks support:
- search by text
- filter by status
- filter by priority
- pagination with page number and page size

This was implemented using `IQueryable` so filtering is translated into SQL instead of loading everything into memory first.

## Error Handling

The project includes global exception handling middleware to return consistent JSON error responses and avoid repeating try-catch logic in controllers.

## How to Run

1. Clone the repository
2. Open the solution in Visual Studio
3. Restore NuGet packages
4. Update the connection string if needed
5. Run EF Core migrations
6. Start the project
7. Open Swagger and test the endpoints

## Example Development Steps

```powershell
Add-Migration InitialCreate
Update-Database

## Key Learnings
- Clean layered architecture and dependency injection
- Secure JWT authentication + role-based authorization
- Efficient querying with EF Core and IQueryable
- Global error handling and consistent API responses