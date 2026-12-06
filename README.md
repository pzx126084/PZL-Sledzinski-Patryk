# PZL-Sledzinski-Patryk

## Opis
Repozytorium demonstracyjne przygotowane w ramach pierwszego zadania laboratoryjnego. Celem projektu jest potwierdzenie praktycznej znajomości podstawowego workflow systemu kontroli wersji Git, w tym pracy z gałęziami (branches), prowadzenia czytelnej historii zmian oraz realizacji procesu Pull Request i Code Review.

## Technologie
* C# 12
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
2. Zbuduj projekt: `dotnet build src/DemoApp/DemoApp.csproj`
3. Uruchom aplikację: `dotnet run --project src/DemoApp/DemoApp.csproj`

## API

- **Bazowy adres:** `http://localhost:5000/api/tasks`
- **Zastosowane podejście:** Controller (`TasksController`) jako główna implementacja oraz Minimal API (`/api/minimal/tasks`) jako implementacja porównawcza.

### Dostępne endpointy

| Metoda | Endpoint | Opis | Kody statusu |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/tasks` | Pobiera listę zadań (opcjonalnie `?status=Todo`) | `200 OK` |
| `GET` | `/api/tasks/{id}` | Pobiera pojedyncze zadanie po ID | `200 OK`, `404 Not Found` |
| `POST` | `/api/tasks` | Tworzy nowe zadanie | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/tasks/{id}` | Aktualizuje istniejące zadanie | `204 No Content`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | Usuwa zadanie | `204 No Content`, `404 Not Found` |

### Przykładowy request (POST / PUT)

```json
{
  "title": "Nauczyć się .NET",
  "description": "Zrobić zadanie z REST API",
  "status": "Todo"
}

```

## Uwierzytelnianie i autoryzacja

### Zastosowany mechanizm
Aplikacja wykorzystuje bezstanowe uwierzytelnianie oparte o tokeny **JWT (JSON Web Token)** w schemacie `Bearer`. Klucz podpisujący tokeny przechowywany jest bezpiecznie poza repozytorium przy użyciu mechanizmu .NET User Secrets (`Jwt:Key`).

### Sposób uzyskania tokenu
Token można uzyskać wysyłając żądanie `POST` na publiczny endpoint `/api/auth/login` z danymi uwierzytelniającymi w formacie JSON (`username` oraz `password`). W odpowiedzi serwer zwraca kod `200 OK` i wygenerowany token.

### Sposób przesłania tokenu
Uzyskany token należy dołączać do żądań w nagłówku HTTP `Authorization: Bearer <twoj_token_jwt>` lub wkleić w oknie **Authorize** w Swagger UI.

### Zastosowane role i claims
* `ClaimTypes.Name` – nazwa zalogowanego użytkownika,
* `ClaimTypes.Role` – rola użytkownika (`Admin` lub `User`),
* `Department` – dział pracownika (`IT` lub `Sales`).

### Zastosowane polityki
* `VerifiedEmployeePolicy` – wymaga posiadania claimu `Department` o wartości `IT`.

### Przykładowe chronione endpointy
* `POST /api/auth/login` – endpoint anonimowy (`[AllowAnonymous]`).
* `GET /api/tasks` – wymaga poprawnego tokenu JWT (brak tokenu zwraca `401 Unauthorized`).
* `POST /api/tasks` – wymaga polityki `VerifiedEmployeePolicy` (brak `Department=IT` zwraca `403 Forbidden`).
* `DELETE /api/tasks/{id}` – wymaga roli `Admin` (brak roli zwraca `403 Forbidden`).
