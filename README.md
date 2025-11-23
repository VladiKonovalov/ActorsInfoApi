# Actor IMDb API

A RESTful API that retrieves actor information from IMDb (and other providers) using web scraping, stores it in an in-memory database, and allows standard CRUD operations with filtering and pagination.

## Tech Stack

- **C# .NET 8.0**
- **Html Agility Pack** for HTML scraping
- **ASP.NET Core Web API** for REST endpoints
- **In-memory database** using List<Actor> with generic repository pattern
- **OAuth Bearer Token Authentication**

## Features

- Full CRUD operations for actors
- Filtering by name (partial match) and rank (range)
- Pagination support
- Web scraping from IMDb and Rotten Tomatoes
- OAuth Bearer token authentication
- Comprehensive error handling and validation

## Project Structure

```
ActorIAPI/
├── Controllers/
│   └── ActorsController.cs
├── Services/
│   ├── ActorService.cs
│   └── IActorService.cs
├── Repositories/
│   ├── ActorRepository.cs
│   └── IActorRepository.cs
├── Models/
│   ├── Actor.cs
│   └── DTOs/
│       ├── ActorSummaryDto.cs
│       ├── CreateActorDto.cs
│       ├── UpdateActorDto.cs
│       └── ActorsQueryDto.cs
├── Data/
│   └── InMemoryDb.cs
├── Providers/
│   ├── IProviderScraper.cs
│   ├── IMDbScraper.cs
│   └── RottenTomatoesScraper.cs
├── Authentication/
│   └── BearerTokenAuthenticationHandler.cs
├── Program.cs
├── appsettings.json
└── ActorIAPI.csproj
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code with C# extension

### Installation

1. Clone the repository
2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```
3. Build the project:
   ```bash
   dotnet build
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

## Authentication

All endpoints require a Bearer token in the Authorization header.

To get an OAuth token:

```bash
POST https://id.sandbox.splitit.com/connect/token
Content-Type: application/x-www-form-urlencoded

grant_type=client_credentials
scope=job.assignment.api
client_secret=kH1kyMSQ3ZB21qkUS1TtsHU24XnzPVQdN9kC0BinCCIRpaZCJW
client_id=SplititJobAssignment
```

Use the token in API requests:
```
Authorization: Bearer <your_token>
```

## API Endpoints

### GET /api/actors

Retrieves a list of actors with optional filtering and pagination.

**Query Parameters:**
- `name` (optional): Filter by name (partial match)
- `rankMin` (optional): Minimum rank filter
- `rankMax` (optional): Maximum rank filter
- `page` (optional): Page number (default: 1)
- `pageSize` (optional): Page size (default: 10, max: 100)

**Example Request:**
```
GET /api/actors?name=Tom&page=1&pageSize=10&rankMin=1&rankMax=100
Authorization: Bearer <token>
```

**Example Response:**
```json
[
  { "id": 123, "name": "Tom Hanks" },
  { "id": 124, "name": "Tom Cruise" }
]
```

### GET /api/actors/{id}

Retrieves actor details by ID.

**Example Request:**
```
GET /api/actors/123
Authorization: Bearer <token>
```

**Example Response:**
```json
{
  "id": 123,
  "name": "Tom Hanks",
  "rank": 4,
  "description": "American actor and filmmaker...",
  "imageUrl": "http://image-url",
  "provider": "IMDb"
}
```

### POST /api/actors

Creates a new actor. Validates that rank is unique.

**Example Request:**
```
POST /api/actors
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "New Actor",
  "rank": 50,
  "description": "Details...",
  "imageUrl": "http://image-url",
  "provider": "Rotten Tomatoes"
}
```

**Example Response:**
```json
{ "id": 130, "name": "New Actor" }
```

### PUT /api/actors/{id}

Updates an existing actor. Ensures updated rank does not duplicate any existing actor.

**Example Request:**
```
PUT /api/actors/123
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Updated Name",
  "rank": 75,
  "description": "New details...",
  "imageUrl": "http://url",
  "provider": "IMDb"
}
```

**Example Response:**
```json
{
  "id": 123,
  "name": "Updated Name",
  "rank": 75,
  "description": "New details...",
  "imageUrl": "http://url",
  "provider": "IMDb"
}
```

### DELETE /api/actors/{id}

Deletes an actor by ID.

**Example Request:**
```
DELETE /api/actors/123
Authorization: Bearer <token>
```

**Example Response:**
```
204 No Content
```

### POST /api/actors/scrape

Scrapes actors from a provider URL and adds them to the database.

**Query Parameters:**
- `provider` (required): Provider name (e.g., "IMDb", "Rotten Tomatoes")
- `url` (required): URL to scrape

**Example Request:**
```
POST /api/actors/scrape?provider=IMDb&url=https://www.imdb.com/list/ls054840033/
Authorization: Bearer <token>
```

## Error Responses

- **400 Bad Request**: Invalid payload, duplicate rank, invalid pagination/filter parameters
- **401 Unauthorized**: Missing or invalid token
- **404 Not Found**: Actor ID not found
- **500 Internal Server Error**: Unexpected error

## Swagger Documentation

When running in Development mode, Swagger UI is available at:
```
https://localhost:5001/swagger
```

## Architecture

The project follows a layered architecture:

1. **Controllers**: Handle HTTP requests and responses
2. **Services**: Business logic layer
3. **Repositories**: Data access layer with generic repository pattern
4. **Data**: In-memory database implementation
5. **Providers**: Web scraping implementations for different providers
6. **Authentication**: Custom Bearer token authentication handler

## Design Patterns

- **Repository Pattern**: For data access abstraction
- **Dependency Injection**: For loose coupling
- **Singleton Pattern**: For in-memory database
- **Scoped Services**: For repositories and services

## License

This project is provided as-is for demonstration purposes.

