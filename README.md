# PZL-Sledzinski-Patryk

## Opis
Repozytorium demonstracyjne przygotowane w ramach pierwszego zadania laboratoryjnego. Celem projektu jest potwierdzenie praktycznej znajomości podstawowego workflow systemu kontroli wersji Git, w tym pracy z gałęziami (branches), prowadzenia czytelnej historii zmian oraz realizacji procesu Pull Request i Code Review.

## Technologie
* C# 13
* .NET 9.0
* ASP.NET Core
* Git & GitHub

## Autor
* Patryk Śledziński (Indeks: 126084)

## Status
Projekt znajduje się obecnie na etapie przygotowania środowiska.

## Uruchomienie i przygotowanie środowiska
Do pobrania i uruchomienia projektu wymagane są:
1. Git
2. .NET 9.0 SDK

Instrukcja uruchomienia:
1. Sklonuj repozytorium: `git clone https://github.com/pzx126084/PZL-Sledzinski-Patryk.git`
2. Zbuduj projekt: `dotnet build TaskManager.Api/TaskManager.Api.csproj`
3. Uruchom aplikację: `dotnet run --project TaskManager.Api/TaskManager.Api.csproj`

## Model domenowy

### Główne encje i ich odpowiedzialność
* **Project** — reprezentuje projekt użytkownika, który grupuje powiązane ze sobą zadania.
* **TaskItem** — reprezentuje pojedyncze zadanie należące do projektu (posiada status, opcjonalny opis i termin).
* **Comment** — reprezentuje komentarz przypisany do konkretnego zadania.

### Najważniejsze relacje
* **Project (1) ➔ (N) TaskItem** — jeden projekt może zawierać wiele zadań, każde zadanie należy do jednego projektu.
* **TaskItem (1) ➔ (N) Comment** — jedno zadanie może posiadać wiele komentarzy, każdy komentarz dotyczy jednego zadania.

### Diagram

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

## Testy

### Framework testowy
- **xUnit** – główny framework do uruchamiania testów jednostkowych i integracyjnych.
- **Moq** – tworzenie atrap (mock/stub) zależności zewnętrznych i repozytoriów.
- **Microsoft.AspNetCore.Mvc.Testing** (`WebApplicationFactory`) – uruchamianie testowej instancji API w pamięci.
- **InMemoryTaskRepository / InMemoryProjectRepository** – repozytoria w pamięci używane w aplikacji i testach.

### Rodzaje testów
- **Testy jednostkowe (`TaskFlow.Tests/Unit`)** – weryfikacja logiki biznesowej serwisu `TaskService`, scenariuszy negatywnych, przypadków brzegowych (edge cases) oraz wyjątków.
- **Testy integracyjne (`TaskFlow.Tests/Integration`)** – weryfikacja endpointów HTTP API, kodów odpowiedzi, konfliktów oraz autoryzacji/autentykacji.

### Sposób uruchomienia
Aby uruchomić wszystkie testy jednym poleceniem:
```bash
dotnet test
```

### Przygotowanie testowej bazy
Baza danych jest izolowana od bazy produkcyjnej. Klasa `CustomWebApplicationFactory` uruchamia aplikację w pamięci z repozytoriami `InMemoryTaskRepository` oraz `InMemoryProjectRepository`.

### Mockowanie integracji
Zewnętrzne zależności (np. `IHolidayService` oraz repozytoria w testach jednostkowych) są zastępowane obiektami mock z biblioteki `Moq`. Dzięki temu testy nie zależą od prawdziwych zewnętrznych API.

### Najważniejsze scenariusze
**Testy jednostkowe:**
- `CreateTask_WithValidData_ShouldCreateTask` – poprawne utworzenie zadania (pozytywny).
- `ChangeStatus_TodoToDone_ShouldSucceed` – dozwolona zmiana statusu (reguła biznesowa).
- `ChangeStatus_DoneToTodo_ShouldFail` – zablokowana zmiana statusu `Done` -> `Todo` (negatywny / wyjątek).
- `CreateTask_OnHoliday_ShouldReturnWarning` – ostrzeżenie przy tworzeniu zadania w święto (edge case / mock).
- `CreateTask_WithInvalidProject_ShouldFail` – błąd przy nieistniejącym projekcie (negatywny / wyjątek).
- `CreateTask_WithEmptyTitle_ShouldFail` – walidacja pustego tytułu (edge case).

**Testy integracyjne API:**
- `GET /api/tasks/{id}` -> `200 OK`
- `GET /api/tasks/{id}` (brak zadania) -> `404 Not Found`
- `POST /api/tasks` (konflikt danych) -> `409 Conflict`
- `GET /api/tasks/{id}` (brak tokenu) -> `401 Unauthorized`
- `DELETE /api/tasks/{id}` (brak wymaganej roli) -> `403 Forbidden`

## Docker i CI/CD

### Budowanie obrazu
docker build -t taskflow:latest .

### Uruchomienie kontenera
docker run -d --name taskflow-app -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development taskflow:latest

### Porty i zmienne środowiskowe
- **Port:** 8080
- **Zmienne:** ASPNETCORE_ENVIRONMENT (np. Development), ASPNETCORE_URLS (http://+:8080)

### Konfiguracja bazy danych
Connection string przekazuje się z zewnątrz przez zmienną środowiskową ConnectionStrings__DefaultConnection. Brak sekretów w Dockerfile i repozytorium. Pipeline CI nie korzysta z produkcyjnej bazy danych.

### Kroki pipeline CI (.github/workflows/ci.yml)
1. Checkout kodu
2. Setup .NET
3. Restore pakietów
4. Build (Release)
5. Test (testy jednostkowe i integracyjne)
6. Kontrola jakości (dotnet format --verify-no-changes)
7. Docker build

### Warunki quality gate
Pipeline kończy się niepowodzeniem, jeśli aplikacja nie kompiluje się, którykolwiek test nie przechodzi, kod nie przechodzi weryfikacji formatowania lub obraz Docker nie może zostać zbudowany.

### Diagnostyka nieudanego pipeline
Wejdź w zakładkę Actions na GitHubie, kliknij nieudany run i rozwiń krok oznaczony ikoną X, aby sprawdzić log błędu.

## Autoryzacja (SimpleAuth)
Endpointy `/api/tasks` wymagają nagłówka `Authorization: Bearer <token>`:
- `valid-admin-token` – pełny dostęp (w tym `DELETE /api/tasks/{id}`)
- `valid-user-token` – dostęp do odczytu i tworzenia zadań (`GET`, `POST`)

## Architektura
Projekt podzielony jest na dwa projekty w ramach rozwiązania `TaskManager.sln`:
- `TaskManager.Api` – aplikacja ASP.NET Core (.NET 9), w której wydzielono encje (`Domain/Entities`), enumy (`Domain/Enums`), DTO (`DTOs`), repozytoria (`Repositories`) oraz logikę biznesową (`Services/TaskService.cs`). Endpointy wystawione są jako Minimal API w `Program.cs`.
- `TaskFlow.Tests` – testy jednostkowe (`Unit`, z użyciem Moq) oraz integracyjne (`Integration`, z `WebApplicationFactory`).

Zależności są wstrzykiwane przez kontener DI (`AddSingleton`).

## Bezpieczeństwo
- W aktualnej wersji w `main` zastosowano uproszczone uwierzytelnianie `SimpleAuth` (nagłówek `Authorization: Bearer <token>`), które sprawdza rolę użytkownika dla operacji usuwania (`401` bez tokenu, `403` dla zwykłego użytkownika).
- W repozytorium i `Dockerfile` nie ma żadnych sekretów ani haseł do bazy danych.
- Tokeny testowe (`valid-admin-token`, `valid-user-token`) służą wyłącznie do lokalnej demonstracji i testów integracyjnych.

## Znane ograniczenia (Known Issues) i dalszy rozwój
- **Trwałość danych:** aktualna wersja na `main` korzysta z repozytoriów w pamięci (`InMemoryTaskRepository`, `InMemoryProjectRepository`), więc po restarcie aplikacji dane wracają do stanu początkowego. Pełna obsługa bazy danych przez EF Core i migracje była realizowana w osobnym branchu/PR (#3).
- **Autoryzacja:** uproszczone tokeny w `SimpleAuth` zamiast pełnego serwera JWT / ASP.NET Core Identity (osobny PR #6).
- **Integracja z usługą świąt:** `DefaultHolidayService` sprawdza obecnie na sztywno jedną datę (25 grudnia) – docelowo integracja z zewnętrznym API (np. Nager.Date) i metody asynchroniczne (PR #8).
- **Globalna obsługa błędów i logowanie:** w `POST /api/tasks` użyto lokalnego `try/catch`; docelowo warto wpiąć middleware `UseExceptionHandler` z `ProblemDetails` i `ILogger` (PR #7).
- **Uruchomienie testów lokalnie:** projekt celuje w `net9.0`, więc na maszynach z samym .NET 8/10 testy uruchamia się z flagą `DOTNET_ROLL_FORWARD=Major dotnet test`.

## Scenariusz demonstracji (na obronę)
1. Uruchomienie aplikacji lokalnie (`dotnet run --project TaskManager.Api/TaskManager.Api.csproj`) lub pokazanie zbudowanego obrazu Docker (`docker build -t taskflow:latest .`).
2. Wysłanie `GET /api/tasks/1` bez nagłówka `Authorization` -> odpowiedź `401 Unauthorized`.
3. Wysłanie `DELETE /api/tasks/1` z tokenem `valid-user-token` -> odpowiedź `403 Forbidden`.
4. Wysłanie `POST /api/tasks` z istniejącym tytułem `"Zadanie startowe"` -> odpowiedź `409 Conflict`.
5. Uruchomienie testów (`dotnet test`) i pokazanie zielonego pipeline'u w zakładce **Actions** na GitHubie.
