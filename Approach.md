# Approach

## Project Structure

```
StudentManagement.API/
├── Controllers/       - API endpoints
├── Data/              - EF Core DbContext
├── DTOs/              - Request and response models
├── Exceptions/        - Custom exception types
├── Middleware/        - Global error handling
├── Migrations/        - EF Core migrations
├── Models/            - Database entities
├── Repositories/      - Data access layer
└── Services/          - Business logic layer
```

## Architecture

I went with a standard layered approach — Controller → Service → Repository. Each layer only talks to the one below it. Interfaces are defined for both services and repositories so dependencies can be injected and mocked in tests.

The idea is to keep controllers thin. They just receive the request, call the service, and return the response. All the actual logic sits in the service layer.

## Key Decisions

### Separate Request DTOs

I didn't put validation attributes on the `Student` entity directly. Instead I created `StudentCreateRequest` and `StudentUpdateRequest` as separate classes with `DataAnnotations`. This keeps the entity clean and gives more control over what fields are accepted per operation.

For the update endpoint, the student ID comes from the URL — not the request body. The body only contains the fields that are actually allowed to change (`Name`, `Email`, `Age`, `Course`). `CreatedDate` is never modified after creation.

### Consistent API Response

All endpoints return the same `ApiResponse<T>` wrapper:
```json
{ "statusCode": 200, "message": "...", "data": { } }
```
This makes it easier for the client to handle responses consistently.

### Exception Handling

There's a custom `NotFoundException` that gets thrown when a student or user isn't found. The `ExceptionMiddleware` catches it and returns a `404`. Any other unhandled exception returns a `500` with a generic message — no stack traces exposed to the client.

This way the controllers stay clean — no try/catch blocks needed, everything flows through the middleware.

### JWT Authentication

Passwords are hashed with SHA-256 before saving. On login, a JWT is generated with the username as a claim, signed with a symmetric key from config, and expires after 2 hours. All student endpoints require a valid token via `[Authorize]`.

### Logging

Built-in `ILogger` is used throughout the service and repository layers. Warnings are logged for things like "user not found" or "student not found for update". Errors are logged in the middleware for unhandled exceptions.

### Unit Tests

Tests are in a separate `StudentManagement.Tests` project using NUnit and Moq. I focused on testing the service layer since that's where the business logic lives. The repository is mocked so tests don't need a database.

### Docker

A `Dockerfile` and `docker-compose.yml` are included. The compose file spins up both the API and a SQL Server container. The API waits for the database to be healthy before starting.
