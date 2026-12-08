# GameStore API

A simple .NET 10 REST API for managing a collection of games.

## Overview

The GameStore API provides endpoints to retrieve game information from an in-memory collection. Currently, the API supports retrieving games by ID.

## API Endpoints

```mermaid
graph TD
    A["Client Request"] --> B{Request Type}
    B -->|GET /games| C["Retrieve All Games"]
    B -->|GET /games/id| D["Retrieve Game by ID"]
    B -->|POST /games| E["Create New Game"]
    
    C --> F["Return List of Games"]
    D --> G["Return Game Object"]
    E --> H["Add Game & Return Created"]
    
    F --> I["200 OK"]
    G --> J["200 OK or 404 Not Found"]
    H --> K["201 Created or 400 Bad Request"]
    
    I --> L["Response to Client"]
    J --> L
    K --> L
```

## Current Implementation

### GET /games/{id}
Retrieves a single game by its ID.

**Request:**
```http
GET http://localhost:5023/games/1
```

**Response:**
```json
{
  "id": 1,
  "name": "Street Rowdy",
  "genre": "Black humour",
  "price": 20.01,
  "releaseDate": "2012-07-03"
}
```

## Games Database

- **Street Rowdy** - Black humour action game (Released: 2012-07-03) - $20.01
- **Heaven Light** - White humour indie game (Released: 2018-05-01) - $8.01

## Technologies

- **.NET 10**
- **C#**
- **ASP.NET Core Minimal APIs**

## Getting Started

### Prerequisites
- .NET 10 SDK

### Running the API
```bash
cd GameStore.Api
dotnet run
```

The API will start on `http://localhost:5023`

## Project Structure

```
GameStore/
├── GameStore.Api/
│   ├── Program.cs           # API endpoint definitions
│   ├── Dtos/
│   │   └── GameDto.cs       # Data transfer object
│   ├── appsettings.json     # Configuration
│   └── GameStore.Api.csproj # Project file
└── README.md
```

## Future Enhancements

- Implement GET /games to retrieve all games
- Implement POST /games to create new games
- Add PUT endpoint for updating games
- Add DELETE endpoint for removing games
- Implement persistent data storage (database)

## Resources

- **Training Video**: [Build REST APIs with .NET by Julio Casal](https://www.youtube.com/watch?v=YbRe4iIVYJk) - Comprehensive guide to building REST APIs with .NET
