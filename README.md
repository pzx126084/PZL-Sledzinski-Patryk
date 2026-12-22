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
