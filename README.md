# Rezerwacje Sal - Web API

Prosty backend do zarządzania salami dydaktycznymi w centrum szkoleniowym. Koordynator może przez API przeglądać dostępne sale, filtrować je według potrzeb, tworzyć i anulować rezerwacje. Projekt celowo nie używa bazy danych — wszystkie dane żyją w pamięci aplikacji, co pozwala skupić się na tym, co ważne: poprawnym routingu, kodach HTTP i walidacji.

## Uruchomienie

Wymagane: .NET 10 SDK lub nowszy.

```bash
dotnet run --project APBD-PJATK-Cw3-s32103/APBD-PJATK-Cw3-s32103.csproj --launch-profile http
```

Po starcie aplikacja jest dostępna pod `http://localhost:5279`. Kilka sal i rezerwacji jest już gotowych do pracy — nie trzeba nic dodawać ręcznie.

## Endpointy

### Sale (`/api/rooms`)

| Metoda | Trasa | Opis |
|--------|-------|------|
| GET | `/api/rooms` | Wszystkie sale. Można zawęzić wyniki query stringiem: `minCapacity`, `hasProjector`, `activeOnly` |
| GET | `/api/rooms/{id}` | Konkretna sala po ID, albo 404 jeśli nie istnieje |
| GET | `/api/rooms/building/{buildingCode}` | Sale z wybranego budynku — kod budynku idzie w ścieżce, nie w query |
| POST | `/api/rooms` | Nowa sala; w odpowiedzi 201 z nagłówkiem `Location` wskazującym na nowy zasób |
| PUT | `/api/rooms/{id}` | Nadpisuje wszystkie pola sali; zwraca zaktualizowany obiekt lub 404 |
| DELETE | `/api/rooms/{id}` | Usuwa salę. Nie pozwala usunąć sali, która ma jeszcze nadchodzące rezerwacje — wtedy 409 |

### Rezerwacje (`/api/reservations`)

| Metoda | Trasa | Opis |
|--------|-------|------|
| GET | `/api/reservations` | Wszystkie rezerwacje. Filtry: `date`, `status`, `roomId` |
| GET | `/api/reservations/{id}` | Jedna rezerwacja po ID lub 404 |
| POST | `/api/reservations` | Nowa rezerwacja — szczegóły walidacji poniżej |
| PUT | `/api/reservations/{id}` | Pełna aktualizacja rezerwacji lub 404 |
| DELETE | `/api/reservations/{id}` | Usuwa rezerwację lub 404 |

Przy tworzeniu rezerwacji API sprawdza kolejno: czy sala istnieje (404), czy jest aktywna (400) i czy nikt inny nie zajął już tego terminu (409).

## Testy

Projekt ma trzy poziomy testowania.

**Testy jednostkowe** — uruchamiane z terminala, nie wymagają działającej aplikacji:

```bash
dotnet test APBD-PJATK-Cw3-s32103.Tests/APBD-PJATK-Cw3-s32103.Tests.csproj
```

22 testy xUnit pokrywają walidację modeli oraz logikę obu kontrolerów — wszystkie reguły biznesowe mają swój test.

**Testy e2e** — pliki `.http` w formacie IntelliJ HTTP Client, otwierane bezpośrednio w Riderze. Każdy request można uruchomić jednym kliknięciem przy uruchomionej aplikacji:

```
APBD-PJATK-Cw3-s32103/rooms.http
APBD-PJATK-Cw3-s32103/reservations.http
```

Pliki obejmują pełny przekrój scenariuszy: poprawne zapytania, brakujące pola, nieistniejące zasoby i konflikty rezerwacji. Stanowią uzupełnienie testów manualnych w Postmanie.

## Struktura projektu

```
APBD-PJATK-Cw3-s32103/
  Models/
    Room.cs              - model sali z atrybutami walidacji
    Reservation.cs       - model rezerwacji z IValidatableObject

  Data/
    AppData.cs           - statyczne listy z danymi startowymi (5 sal, 5 rezerwacji)

  Controllers/
    RoomsController.cs        - pełne CRUD dla sal
    ReservationsController.cs - pełne CRUD dla rezerwacji z regułami biznesowymi

  Program.cs             - konfiguracja aplikacji (AddControllers, MapControllers)

  rooms.http             - testy e2e sal (IntelliJ HTTP Client)
  reservations.http      - testy e2e rezerwacji (IntelliJ HTTP Client)

APBD-PJATK-Cw3-s32103.Tests/
  Models/
    ReservationValidationTests.cs  - testy walidacji modelu
  Controllers/
    RoomsControllerTests.cs        - testy kontrolera sal
    ReservationsControllerTests.cs - testy kontrolera rezerwacji
  TestCollectionConfig.cs          - wyłączenie równoległości testów (wspólny stan statyczny)
```

## Decyzje projektowe

### Jeden plik na dane startowe
`AppData` to zwykła statyczna klasa z dwiema listami. Kontrolery korzystają z nich bezpośrednio — nie ma tu żadnej dodatkowej warstwy, bo zadanie tego nie wymaga i tylko dodałaby szumu. Klasa ma też metodę `Reset()`, która przydaje się przy testach, żeby każdy test startował z tym samym zestawem danych.

### Walidacja na dwa sposoby
Proste rzeczy — brak nazwy, ujemna pojemność — obsługują atrybuty `[Required]` i `[Range]`. ASP.NET Core sam odrzuca wtedy request z 400, zanim kod kontrolera w ogóle się uruchomi. Bardziej złożona reguła, że koniec rezerwacji musi być po jej początku, trafia do `IValidatableObject` w modelu `Reservation` — to jedyne miejsce, gdzie można porównać dwa pola naraz.

### Filtrowanie bez osobnego endpointu
`GET /api/rooms` i `GET /api/rooms?minCapacity=20&hasProjector=true` to ten sam endpoint z opcjonalnymi parametrami query. Nie ma potrzeby tworzyć osobnej trasy `/search` — query string naturalnie nadaje się do filtrowania, a routing nie ma tu żadnego konfliktu.

### Kolejność reguł przy tworzeniu rezerwacji
Trzy reguły biznesowe są sprawdzane po kolei i każda może wcześniej przerwać request. Najpierw sprawdzamy, czy sala w ogóle istnieje — bez sensu sprawdzać jej status, jeśli jej nie ma. Potem czy jest aktywna. Dopiero na końcu, gdy wiemy że sala jest OK, sprawdzamy czy termin jest wolny. Dzięki temu kody błędów są jednoznaczne i łatwe do przetestowania.

### Testy sekwencyjne zamiast równoległych
xUnit domyślnie uruchamia klasy testowe równolegle. Przy wspólnym stanie statycznym (`AppData`) dwa testy modyfikujące listę jednocześnie to pewny crash. Zamiast komplikować architekturę, wyłączyłem równoległość jedną linią w `TestCollectionConfig.cs` — przy tej skali projektu różnica w czasie wykonania jest niezauważalna.

## Reguły biznesowe

| Sytuacja | Co zwraca API |
|----------|--------------|
| Próba rezerwacji sali, która nie istnieje | 404 Not Found |
| Próba rezerwacji sali oznaczonej jako nieaktywna | 400 Bad Request |
| Nowa rezerwacja nachodzi na istniejącą (ten sam dzień, ta sama sala) | 409 Conflict |
| Próba usunięcia sali z nadchodzącymi rezerwacjami | 409 Conflict |
| Brakujące wymagane pole lub pojemność mniejsza od 1 | 400 Bad Request |
| Godzina końca wcześniejsza lub równa godzinie początku | 400 Bad Request |
