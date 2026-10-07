# ServiceHub

ServiceHub is an ASP.NET Core Web API for managing internal service requests.

The system provides a complete workflow from request creation to technician assignment and completion, with authentication and role-based authorization.

## Technologies

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- FluentValidation
- LINQ
- Git & GitHub

## Architecture

The solution follows a Clean Architecture approach:

- **ServiceHub.API** - Controllers, API endpoints and configuration
- **ServiceHub.Application** - DTOs, interfaces, validation and workflow contracts
- **ServiceHub.Domain** - Domain entities and business models
- **ServiceHub.Infrastructure** - EF Core, Identity and repository implementations

## Roles

### Employee
- Create service requests
- View their own requests
- View request details

### Manager
- View active service requests
- Filter and paginate requests
- Assign requests to technicians

### Technician
- View assigned requests
- Start assigned requests
- Complete requests

### Admin
- View users
- Manage user roles
- Reset user passwords

## Service Request Workflow

```text
Submitted
    ↓
Assigned
    ↓
In Progress
    ↓
Completed




Security : 

Sensitive configuration is not stored in the repository.
The following values are configured locally using .NET User Secrets:
- Database connection string
- JWT signing key
- Administrator credentials

Running the Project: 

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Configure the required User Secrets.
4. Apply Entity Framework Core migrations.
5. Run ServiceHub.API.
6. Use Swagger to test the endpoints.

Future Improvements :

- Request history / audit trail
- Global exception handling
- Unit and integration tests
- Additional reporting and search features