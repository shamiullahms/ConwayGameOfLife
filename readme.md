# Conway's Game of Life API (.NET 8)

Simple REST API with SQLite persistence (state survives restarts).

## Quick Start

```bash
cd ConwayGameOfLife.API
dotnet restore
dotnet run
# Open Swagger (URL shown in console)
# https://localhost:5232/swagger
```

## Endpoints

- **POST** `/api/GameOfLife` → Upload board (returns ID)  
- **GET** `/api/GameOfLife/{id}` → Get current state  
- **PUT** `/api/GameOfLife/{id}/next` → Next generation  
- **PUT** `/api/GameOfLife/{id}/advance/{n}` → Advance N generations  
- **PUT** `/api/GameOfLife/{id}/final?maxAttempts=50` → Final state (422 if no convergence)

## Tests

```bash
cd ConwayGameOfLife.Tests
dotnet test
```

## Architecture

Controllers → Services → EF Core + SQLite  
DB paths:
- Dev: `DB/dev/gameoflife-dev.db`  
- Prod: `DB/prod/gameoflife-prod.db`
```
