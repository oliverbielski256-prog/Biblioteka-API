# Biblioteka API

Proste REST API (ASP.NET Core 8 + Entity Framework Core + SQLite) z encjami Autor, Książka i Egzemplarz.

## Uruchomienie

```bash
dotnet run
```

Baza `library.db` tworzy się sama (migracje są stosowane przy starcie).

## Endpointy

| Zasób | Trasy |
|-------|-------|
| `/authors` | GET, GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/books` | GET (opcjonalnie `?authorId=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |
| `/copies` | GET (opcjonalnie `?bookId=`), GET `/{id}`, POST, PUT `/{id}`, DELETE `/{id}` |

Kody: 200 (GET), 201 (POST), 204 (PUT i DELETE), 400 (walidacja), 404 (brak zasobu).

Przykład: `POST /books` `{ "title": "Pan Tadeusz", "year": 1834, "authorId": 1 }`
zwraca książkę z zagnieżdżonym obiektem `author` (`id`, `first_name`, `last_name`).

## Testy

Pliki `index.html` i `main.js` (testy jednostkowe) leżą w `wwwroot`. Po `dotnet run` otwórz `http://localhost:5000/`.
