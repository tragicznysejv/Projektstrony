# BookSystem – dokumentacja techniczna

Wirtualna biblioteka inspirowana Goodreads. ASP.NET Core MVC (.NET 10), Entity Framework Core (SQL Server), ASP.NET Core Identity.

## Struktura rozwiązania

| Projekt | Zawartość |
|---|---|
| BookSystem.Model | Encje: Book, Author, Comment, Shelf, User |
| BookSystem.Database | BookSystemDbContext, relacje, indeksy unikalne, migracje |
| BookSystem.UI.AspNet | Kontrolery, widoki, strony Identity, seedery danych |
| BookSystem.Tests | Testy jednostkowe (xUnit + EF Core InMemory) |

## Role

- **Gość** – przeglądanie i wyszukiwanie książek oraz autorów
- **User** – recenzje (jedna na książkę, ocena 1–5), półka i ulubione, edycja profilu
- **Admin** – uprawnienia User oraz usuwanie dowolnych recenzji

## Dane startowe

Przy uruchomieniu aplikacja wykonuje migracje i wczytuje dane z `SeedData/authors.csv`, `books.csv` i `covers.csv`. Tworzy też role oraz konto administratora.

Okładki książek pochodzą z Open Library.

## Generowanie dokumentacji

```
dotnet tool update -g docfx
docfx docfx.json --serve
```

Podgląd: http://localhost:8080. Gotowa strona trafia do folderu `_site`.
