# Student Management API

A simple REST API built with ASP.NET Core (.NET 10) to manage student records. Uses JWT for authentication and Entity Framework Core for database access.

## Tech Stack

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core with SQL Server
- JWT Bearer Authentication
- Swagger UI

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server or LocalDB

### Setup

1. Clone the repo
2. Check the connection string in `appsettings.json` — update it if needed:
   ```json
   "ConnectionStrings": {
     "DbConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=StudentDB;Integrated Security=True;"
   }
   ```
3. Run migrations to create the database:
   ```bash
   dotnet ef database update
   ```
4. Start the API:
   ```bash
   dotnet run --project StudentManagement.API
   ```
5. Open Swagger at `https://localhost:<port>/swagger`

---

## Authentication

All student endpoints are protected. You need to register and login first to get a token.

### Register — `POST /api/auth/register`

Creates a new user. Passwords are hashed before saving, never stored as plain text.

```json
{
  "name": "admin",
  "password": "secret123"
}
```

Response:
```json
{
  "statusCode": 200,
  "message": "User registered successfully.",
  "data": null
}
```

If the username is already taken:
```json
{
  "statusCode": 400,
  "message": "User already exists",
  "data": null
}
```

---

### Login — `POST /api/auth/login`

Returns a JWT token valid for 2 hours. Pass this token in the `Authorization` header for all student requests.

```json
{
  "name": "admin",
  "password": "secret123"
}
```

Response:
```json
{
  "statusCode": 200,
  "message": "Success",
  "data": {
    "token": "<jwt_token>"
  }
}
```

In Swagger, click **Authorize** and enter `Bearer <your_token>`.

---

## Student Endpoints

All responses follow the same format:
```json
{
  "statusCode": 200,
  "message": "...",
  "data": { }
}
```

---

### `GET /api/students`

Returns all students.

```json
{
  "statusCode": 200,
  "message": "Success",
  "data": [
    {
      "id": 1,
      "name": "John Doe",
      "email": "john@example.com",
      "age": 21,
      "course": "Computer Science",
      "createdDate": "2025-01-01T00:00:00Z"
    }
  ]
}
```

---

### `GET /api/students/{id}`

Returns a student by ID. Returns 404 if not found.

```json
{
  "statusCode": 404,
  "message": "Student with ID 99 not found.",
  "data": null
}
```

---

### `POST /api/students`

Adds a new student. `createdDate` is set automatically on the server.

Request body:
```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "age": 21,
  "course": "Computer Science"
}
```

Returns `201` on success. Returns `400` with validation errors if the input is invalid.

---

### `PUT /api/students/{id}`

Updates an existing student. ID goes in the URL. Only `name`, `email`, `age`, and `course` can be changed — `createdDate` is never touched.

Request body:
```json
{
  "name": "Jane Doe",
  "email": "jane@example.com",
  "age": 22,
  "course": "Data Science"
}
```

Returns `404` if the student doesn't exist.

---

### `DELETE /api/students/{id}`

Deletes a student by ID. Returns `404` if not found.

---

## Error Handling

Any unhandled server error returns:
```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred."
}
```

---

## Running Tests

```bash
dotnet test
```

Tests are in the `StudentManagement.Tests` project using NUnit and Moq.

---

## Docker

To run with Docker Compose (includes SQL Server):

```bash
docker-compose up --build
```

> Make sure to run migrations after the containers are up.
