# TaskFlow (PZL-Sledzinski-Patryk)

## Opis
Backend API w ASP.NET Core (.NET 9) do zarządzania projektami i zadaniami. Projekt powstał w ramach przedmiotu jako kompletna aplikacja z bazą danych EF Core (SQLite), uwierzytelnianiem JWT, testami automatycznymi, Dockerem i CI na GitHub Actions.

## Technologie
- C# 13
- .NET 9.0 / ASP.NET Core (Minimal API, OpenAPI)
- Entity Framework Core 9.0 + SQLite
- JWT Bearer Authentication
- xUnit, Moq, `WebApplicationFactory`
- Docker & GitHub Actions

## Autor
- Patryk Śledziński (Indeks: 126084)

## Uruchomienie lokalne
Wymagania:
1. Git
2. .NET 9.0 SDK (na maszynach bez runtime .NET 9 testy można uruchomić z `DOTNET_ROLL_FORWARD=Major`)

Kroki:
1. Sklonuj repozytorium: `git clone https://github.com/pzx126084/PZL-Sledzinski-Patryk.git`
2. Zbuduj projekt: `dotnet build TaskManager.Api/TaskManager.Api.csproj`
3. Uruchom aplikację: `dotnet run --project TaskManager.Api/TaskManager.Api.csproj`

Przy starcie aplikacji automatycznie wykonywana jest migracja bazy danych SQLite (`taskflow.db`) oraz dodawane są dane startowe (`TaskFlow Demo` i `"Zadanie startowe"`, `Id = 1`).

## Architektura
Rozwiązanie `TaskManager.sln` składa się z dwóch projektów:
- `TaskManager.Api` – aplikacja ASP.NET Core (Minimal API):
  - `Domain/` – encje (`Project`, `TaskItem`, `Comment`) i enum `TaskItemStatus`
  - `DTOs/` – `TaskItemDto`
  - `Data/` – `AppDbContext` oraz folder `Migrations/`
  - `Repositories/` – interfejsy i implementacje EF Core (`EfTaskRepository`, `EfProjectRepository`)
  - `Services/` – logika biznesowa (`TaskService`) i klient zewnętrznego API (`NagerHolidayService`)
- `TaskFlow.Tests` – testy jednostkowe (`Unit`) oraz integracyjne (`Integration`).

Zależności rejestrowane są w kontenerze DI w `Program.cs` (`AddDbContext`, `AddScoped`, `AddHttpClient`).

## Model domenowy
- **Project** – grupuje powiązane zadania (`Id`, `Name`, `Description`, `CreatedAt`).
- **TaskItem** – pojedyncze zadanie (`Id`, `Title`, `Description`, `DueDate`, `Status`, `ProjectId`).
- **Comment** – komentarz przypisany do zadania (`Id`, `Content`, `AuthorName`, `CreatedAt`, `TaskItemId`).

Relacje:
- **Project (1) ➔ (N) TaskItem** (usuwanie kaskadowe)
- **TaskItem (1) ➔ (N) Comment** (usuwanie kaskadowe)

```mermaid
erDiagram
    Project ||--o{ TaskItem : "1:N"
    TaskItem ||--o{ Comment : "1:N"

    Project {
        int Id PK
        string Name "required"
        string Description "optional"
        DateTime CreatedAt
    }
    TaskItem {
        int Id PK
        string Title "required"
        string Description "optional"
        DateTime DueDate "optional"
        TaskItemStatus Status
        int ProjectId FK
    }
    Comment {
        int Id PK
        string Content "required"
        string AuthorName "required"
        DateTime CreatedAt
        int TaskItemId FK
    }
```

## API i integracja zewnętrzna
- `POST /api/auth/token` – generuje token JWT dla roli `Admin` (`username: "admin"`) lub `User`.
- `GET /api/tasks/{id}` – pobiera zadanie (`200 OK`, `404 Not Found`, `401 Unauthorized`).
- `POST /api/tasks` – tworzy zadanie z walidacją (`201 Created`, `400 Bad Request`, `409 Conflict`).
- `DELETE /api/tasks/{id}` – usuwa zadanie, tylko rola `Admin` (`204 No Content`, `403 Forbidden`, `404 Not Found`).

W środowisku `Development` włączone jest OpenAPI (`AddOpenApi()` / `MapOpenApi()`). Do sprawdzania świąt w Polsce używany jest asynchroniczny `NagerHolidayService` (`date.nager.at`) z timeoutem 5 s i lokalnym fallbackiem (25 grudnia).

## Bezpieczeństwo i obsługa błędów
- Uwierzytelnianie oparte o **JWT Bearer** (`HmacSha256`) z walidacją `Issuer`, `Audience`, czasu ważności i klucza podpisu.
- Polityka `AdminOnly` wymaga roli `Admin` dla operacji usuwania zadań (`DELETE /api/tasks/{id}`).
- Globalny handler wyjątków (`UseExceptionHandler`) zwraca odpowiedzi w formacie **ProblemDetails (RFC 7807)** z odpowiednimi kodami HTTP (`400`, `404`, `409`, `500`), a `ILogger` loguje operacje i błędy.
- Brak sekretów do bazy w `Dockerfile`; connection string można przekazać zmienną środowiskową `ConnectionStrings__DefaultConnection`.

## Testy
Frameworki: **xUnit**, **Moq**, **Microsoft.AspNetCore.Mvc.Testing** (`WebApplicationFactory`), **EF Core InMemory**.

Uruchomienie:
```bash
dotnet test
# lub bez lokalnego runtime .NET 9:
DOTNET_ROLL_FORWARD=Major dotnet test
```

- **Testy jednostkowe (`TaskFlow.Tests/Unit`, 6 testów):** tworzenie zadania, dozwolona zmiana `Todo -> Done`, blokada `Done -> Todo`, ostrzeżenie na święto (mock `IHolidayService`), brak projektu, pusty tytuł.
- **Testy integracyjne (`TaskFlow.Tests/Integration`, 5 testów):** `CustomWebApplicationFactory` podmienia SQLite na izolowaną bazę `InMemoryDatabase`. Sprawdzane kody: `200`, `404`, `409`, `401`, `403`.

## Docker i CI/CD
Budowanie i uruchomienie kontenera:
```bash
docker build -t taskflow:latest .
docker run -d --name taskflow-app -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development taskflow:latest
```

Pipeline GitHub Actions (`.github/workflows/ci.yml`) uruchamia się na `push` (`main`, `feature/*`) oraz `pull_request` (`main`) i wykonuje:
1. Checkout kodu
2. Setup .NET (`9.0.x`)
3. `dotnet restore`
4. `dotnet build --configuration Release`
5. `dotnet test --configuration Release`
6. `dotnet format --verify-no-changes`
7. `docker build -t taskflow:ci .`

## Znane ograniczenia (Known Issues) i dalszy rozwój
- Endpoint `POST /api/auth/token` ma charakter demonstracyjny (brak rejestracji i haseł w bazie danych).
- Klucz JWT znajduje się w `appsettings.json` wyłącznie do lokalnego demo (docelowo User Secrets / zmienne środowiskowe).
- Brak pełnych endpointów CRUD dla encji `Project` i `Comment`.
- Dalszy rozwój: pełne ASP.NET Core Identity, rozbudowa API o projekty i komentarze, `docker-compose` z PostgreSQL oraz raport pokrycia kodu w CI.

## Scenariusz demonstracji
1. Uruchomienie aplikacji (`dotnet run --project TaskManager.Api/TaskManager.Api.csproj`) lub kontenera Docker.
2. Pobranie tokenu JWT przez `POST /api/auth/token` dla użytkowników `admin` i `user`.
3. `GET /api/tasks/1` bez tokenu -> `401 Unauthorized`, z tokenem -> `200 OK`.
4. `DELETE /api/tasks/1` z tokenem `user` -> `403 Forbidden`.
5. `POST /api/tasks` z duplikatem `"Zadanie startowe"` -> `409 Conflict` (`ProblemDetails`).
6. Uruchomienie testów (`dotnet test`) i pokazanie zielonego pipeline'u w zakładce **Actions** na GitHubie.
