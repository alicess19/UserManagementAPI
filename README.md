# User Management API

User Management API is an ASP.NET Core Web API created for the Microsoft Back-End Development with .NET course.

The project demonstrates CRUD operations, input validation, debugging, centralized error handling, request logging, and token-based authentication.

## Project scenario

TechHive Solutions requires an internal API that allows the Human Resources and Information Technology departments to create, retrieve, update, and delete user records.

## Features

- Retrieve all users
- Retrieve one user by ID
- Create users
- Update users
- Delete users
- Validate user input
- Reject duplicate email addresses
- Return standardized JSON error responses
- Protect API endpoints with bearer-token authentication
- Log HTTP methods, request paths, response status codes, and execution time
- Provide OpenAPI documentation

## Technologies

- ASP.NET Core
- .NET 10
- C#
- OpenAPI
- Thread-safe in-memory storage
- Microsoft Copilot

## Project structure

```text
UserManagementAPI
├── Controllers
├── DTOs
├── Exceptions
├── Middleware
├── Models
├── Services
├── Program.cs
├── appsettings.json
└── UserManagementAPI.http
```

## Run the project

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the API:

```bash
dotnet run --urls http://localhost:5000
```

Open the OpenAPI document:

```text
http://localhost:5000/openapi/v1.json
```

## Authentication

All API endpoints require the following header:

```http
Authorization: Bearer techhive-api-token
```

The token is included only for educational demonstration purposes.

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/users` | Retrieve all users |
| GET | `/api/users/{id}` | Retrieve a user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user |

## Example request

```http
POST /api/users
Authorization: Bearer techhive-api-token
Content-Type: application/json
```

```json
{
  "name": "Emma Carter",
  "email": "emma.carter@example.com",
  "department": "Cybersecurity"
}
```

## Validation rules

- Name is required
- Name must contain between 2 and 100 characters
- Email is required
- Email must have a valid format
- Email must be unique
- Department is required
- Department must contain between 2 and 100 characters

## HTTP responses

| Status | Meaning |
|---|---|
| 200 | Request completed successfully |
| 201 | User created successfully |
| 204 | User deleted successfully |
| 400 | Invalid input |
| 401 | Missing or invalid token |
| 404 | User not found |
| 409 | Email already exists |
| 500 | Unexpected server error |

## Middleware pipeline

The middleware pipeline is configured in the following order:

1. Error-handling middleware
2. Token-authentication middleware
3. Request-logging middleware
4. API controllers

## Error handling

Exceptions are captured by centralized error-handling middleware.

Error responses use a consistent JSON structure:

```json
{
  "error": "User with ID 999 was not found.",
  "statusCode": 404,
  "traceId": "request-trace-id"
}
```

## Logging

The logging middleware records:

- HTTP method
- Request path
- Response status code
- Request execution time

Example:

```text
HTTP GET /api/users responded with 200 in 12 ms
```

## Bugs identified and fixed

The initial API implementation contained several potential issues:

- Empty names could be accepted
- Invalid email addresses could be accepted
- Duplicate email addresses could be stored
- Requests for missing users could return incorrect responses
- Unhandled exceptions could interrupt request processing
- API endpoints could be accessed without authentication
- Requests and responses were not logged
- User identifiers could be generated unsafely during concurrent requests

The final implementation resolves these issues through DTO validation, custom exceptions, centralized middleware, token validation, concurrent storage, and atomic identifier generation.

## Microsoft Copilot usage

Microsoft Copilot was used during the project to:

- Scaffold the ASP.NET Core API structure
- Generate the initial CRUD endpoint design
- Review DTO validation rules
- Identify missing validation for names and email addresses
- Identify incorrect handling of non-existent users
- Recommend centralized exception handling
- Improve duplicate-email detection
- Suggest thread-safe in-memory storage
- Generate logging middleware
- Generate bearer-token validation middleware
- Review the middleware pipeline order
- Suggest test cases for valid input, invalid input, missing users, duplicate emails, and invalid tokens

Copilot suggestions were reviewed and adapted before being included in the final project.

## Testing

The API was tested using command-line HTTP requests.

Tested scenarios include:

- Retrieve all users
- Retrieve an existing user
- Retrieve a missing user
- Create a valid user
- Create a user with an invalid email
- Create a user with missing fields
- Create a user with a duplicate email
- Update an existing user
- Update a missing user
- Delete an existing user
- Delete a missing user
- Access the API without a token
- Access the API with an invalid token
- Access the API with a valid token