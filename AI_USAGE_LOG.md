# Rejestr wykorzystania AI — TaskFlow

| Obszar | Cel | Rezultat | Sposób weryfikacji | Decyzja |
|---|---|---|---|---|
| Testy | Podpowiedź przypadków brzegowych dla `TaskService` | Lista scenariuszy (pusty tytuł, brak projektu, święto, blokada zmiany `Done -> Todo`) | Ręczne sprawdzenie z kodem serwisu i uruchomienie `dotnet test` | zmodyfikowane i przyjęte |
| Docker i CI/CD | Szkic `Dockerfile` i `.github/workflows/ci.yml` | Gotowy multi-stage `Dockerfile` oraz workflow GitHub Actions | Poprawka wersji .NET w CI (`8.0.x` -> `9.0.x`), sprawdzenie builda i pipeline'u | poprawione i przyjęte |
| Dokumentacja | Uporządkowanie struktury `README.md` | Uzupełnione sekcje (architektura, bezpieczeństwo, ograniczenia, scenariusz demo) | Porównanie z faktycznym kodem w `main`, usunięcie nieaktualnych wzmianek | zmodyfikowane i przyjęte |
| Code review | Przegląd projektu przed oddaniem | Wyłapanie literówek, nieużywanego `src/DemoApp/` i nieaktualnego pliku `.http` | Ręczne sprawdzenie `git diff` oraz `dotnet build` | przyjęte |
