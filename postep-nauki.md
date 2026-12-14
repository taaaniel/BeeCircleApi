# BeeCircle backend: postęp nauki

Ostatnia aktualizacja: 2026-12-14.

## Jak pracujemy

- Użytkownik uczy się programowania i sam pisze kod. Asystent nie implementuje ćwiczeń za niego, chyba że użytkownik wyraźnie zmieni tę zasadę.
- Tłumacz nowe pojęcia od podstaw, prostym językiem. Nie zakładaj znajomości C# ani backendu.
- Prowadź małymi krokami: wyjaśnij cel, podaj wskazówki i sprawdź pracę użytkownika. Jeśli utknie, pokaż prosty przykład i dokładnie wyjaśnij, jak go zastosować.
- Fiszki zapisuj w `flichard.md` tylko na prośbę użytkownika. Każda ma zawierać krótkie pytanie, odpowiedź i obszerne wyjaśnienie.
- Rozmawiamy po polsku.

## Materiały i cel

- Dokumentacja nauki: https://github.com/taaaniel/BeeCircleApp/tree/main/docs/backend-learning
- Realizujemy ścieżkę po kolei, od M1: Hello API, przez bazę danych, uwierzytelnianie i kolejne funkcje.
- Backend ma być zgodny z kontraktami istniejącego frontendu BeeCircle.
- Ważna zasada na przyszłość: użytkownik może należeć do wielu kół i mieć różne role w każdym. Dane i uprawnienia trzeba ograniczać do właściwego koła.

## Projekt i środowisko

- Katalog roboczy to folder zawierający ten plik.
- `BeeCircle.sln` grupuje projekt API `src/BeeCircle.Api/BeeCircle.Api.csproj`.
- Projekt celuje w .NET 10 i używa ASP.NET Core Minimal APIs.
- Podczas zakładania projektu dostępne były SDK 9 oraz przedpremierowe SDK 11, a runtime .NET 10 był zainstalowany. Dokumentacja zaleca SDK 10 LTS; jego instalacji nie potwierdzono. Budowanie korzystało z przedpremierowego SDK i wyświetlało informację `NETSDK1057`.
- Do uruchomienia lokalnego używaliśmy `dotnet run --project src/BeeCircle.Api --launch-profile http`; profil wskazuje `http://localhost:5268`.
- `flichard.md` zawiera fiszki z pierwszych lekcji, m.in. API, DTO, NuGet, OpenAPI i Swagger.

## Co już zrobiliśmy

- Użytkownik uruchomił szablon API i zobaczył odpowiedź endpointu pogodowego.
- Utworzył grupę tras `/api` przez `MapGroup` i przeniósł przykładową pogodę pod `/api/weatherforecast`.
- Poznał podstawy: HTTP, GET, endpoint, JSON, `MapGroup`, `MapGet`, `record`, DTO, zmienne oraz `TypedResults.Ok`.
- Zdefiniował `HealthResponse` z właściwościami `Status` i `Timestamp`.
- Dodał GET `/api/health`, który tworzy odpowiedź ze statusem `"ok"` i czasem `DateTimeOffset.UtcNow`.
- Użytkownik uruchomił endpoint i podał odpowiedź z `status: "ok"` oraz czasem z przesunięciem `+00:00`. Ten endpoint obecnie zawsze zwraca `"ok"`; nie sprawdza jeszcze bazy danych ani innych zależności.
- Dokument OpenAPI jest mapowany tylko w środowisku Development.
- Przykładowy kod pogodowy został usunięty z `Program.cs` i pliku `.http`.
- `HealthResponse` został przeniesiony do `Features/Health/HealthResponse.cs` z namespace `BeeCircle.Api.Features.Health`.
- Dodano pakiet NuGet `Swashbuckle.AspNetCore` w wersji `10.0.1` zgodnej z natywnym OpenAPI .NET 10.
- Dodano `AddSwaggerGen()` oraz middleware `UseSwagger()` i `UseSwaggerUI()` w bloku Development.
- Swagger UI działa pod `/swagger`, pokazuje endpoint `/api/health` i umożliwia wykonanie żądania.
- Build `BeeCircle.sln` przeszedł pomyślnie po naprawie konfliktu zależności NuGet.

## Na czym stanęliśmy

M1: Hello API został potwierdzony:

1. `/api/health` zwraca kod 200 i JSON `status: "ok"` z timestampem UTC.
2. `/openapi/v1.json` opisuje endpoint i schemat `HealthResponse`.
3. Swagger UI działa w Development pod `/swagger` i nie jest konfigurowany do działania poza tym środowiskiem.
4. Kod pogodowy został usunięty.
5. `HealthResponse` znajduje się w osobnym folderze i pliku feature.
6. Pakiety NuGet są zgodne, a build kończy się bez błędów.

## Co robimy dalej

M2 zostało rozpoczęte. Utworzyliśmy klasę `Circle` z właściwościami `Id`, `Name` i `Description` oraz listę `List<Circle>` przechowującą dwa przykładowe koła w pamięci. Dodano endpoint `GET /api/circles`, który zwraca listę jako JSON i build projektu przechodzi.

Dodano również `GET /api/circles/{id}`. Koła o `Id = 1` i `2` zwracają `200 OK`, a żądanie `/api/circles/4` zwraca `404 Not Found`, ponieważ zasób nie istnieje. Niepoprawna wartość parametru, np. `abc`, może zostać zakwalifikowana jako `400 Bad Request` przez bindowanie typu `int`.

Dodano także `POST /api/circles` z osobnym DTO `CreateCircleRequest`. JSON zostaje deserializowany do obiektu żądania, backend nadaje największy dotychczasowy `Id` plus jeden, dodaje `Circle` do listy i zwraca `201 Created` z adresem nowego zasobu.

Dodano również część operacji aktualizacji. DTO `UpdateCircleRequest` używa opcjonalnych właściwości `string? Name` i `string? Description`, dzięki czemu endpoint `PATCH` może zmienić tylko przekazane pola. Pole `Name` pozostaje bez zmiany, gdy klient przesła tylko `Description`, i odwrotnie. Dane nadal są przechowywane tylko w pamięci i znikają po restarcie procesu.

Rozpoczęto walidację danych wejściowych. W `POST /api/circles` użytkownik samodzielnie dodał sprawdzenia `request.Name` przed utworzeniem koła: pusta nazwa (`string.IsNullOrWhiteSpace`) oraz nazwa dłuższa niż 100 znaków. Oba przypadki zwracają `400 Bad Request` przez `Results.BadRequest("...")`. Pusta nazwa została przetestowana w Swaggerze i zwraca `400` z komunikatem `Name is required.`. Zauważył też, że po zmianie kodu trzeba zrestartować `dotnet run`, a walidacja musi używać `request`, bo `newCircle` jeszcze nie istnieje.

Ustalone reguły dla `Name`: nie może być puste, maksymalnie 100 znaków (użytkownik zdecydował o 100, mimo propozycji 50), bez spacji i białych znaków na początku i końcu oraz bez znaków specjalnych na początku i końcu (dozwolone litery, w tym polskie, i cyfry). Reguły dla `Description` nie zostały jeszcze ustalone.

Następny krok: dodać sprawdzenie spacji na brzegach przez porównanie `request.Name` z `request.Name.Trim()`, potem sprawdzenie pierwszego i ostatniego znaku przez `Name[0]`, `Name[^1]` i `char.IsLetterOrDigit`. Przetestować: `" Ula"`, `"Ula "`, `"Ula"`, nazwę ze 101 znakami. Dalej: ustalić reguły dla `Description`, ta sama walidacja w `PATCH` (gdzie `null` oznacza „nie zmieniaj”), ładniejszy format błędów (`Results.ValidationProblem`), a potem trwała baza danych zamiast listy.

Uruchamianie na Macu: SDK .NET 10.0.405 jest w `~/.dotnet`. Wystarczy `cd src/BeeCircle.Api` i `dotnet run` (profil `http`, port 5268) albo `dotnet watch`. Debugowanie F5 w VS Code nie działa, bo rozszerzenia C# i C# Dev Kit nie ładują się na tym komputerze. Konfiguracja w `.vscode/` wskazuje teraz `~/.dotnet` (wcześniej ścieżki z Windowsa).

Przy sprawdzaniu formatu czasu zwróć uwagę, że dotychczasowe API zwracało poprawne UTC jako `+00:00`, a dokument konwencji wspomina także zapis z `Z`. Nie zmieniaj formatu bez sprawdzenia kontraktu i rzeczywistych wymagań frontendu.

## Co warto umieć po dzisiejszej lekcji

To lista do powtórki, a nie założenie, że wszystko jest już opanowane:

- Własnymi słowami wyjaśnić, czym są backend, API, endpoint oraz żądanie i odpowiedź HTTP.
- Rozpoznać metodę GET oraz kody 200 i 404.
- Odczytać prosty JSON i odróżnić nazwę pola od jego wartości.
- Wyjaśnić, po co są `MapGroup`, `MapGet` i `app.Run()`.
- Odczytać prostą funkcję endpointu z `() =>` i `return`.
- Rozróżnić nazwę zmiennej od tekstu w cudzysłowie oraz rozumieć podstawowe znaczenie `var` i `new`.
- Wyjaśnić, czym są `record`, właściwość i DTO, oraz utworzyć prosty obiekt na podstawie typu.
- Wyjaśnić, co przekazujemy do `TypedResults.Ok` i skąd bierze się HTTP 200.
- Rozróżnić `DateTimeOffset` od `TimeSpan` i wiedzieć, że `UtcNow` zwraca aktualny czas UTC.
- Uruchomić aplikację, sprawdzić endpoint i przeczytać podstawowy komunikat błędu kompilacji.
- Wyjaśnić różnicę między klasą a rekordem oraz między `public`, `private`, `get` i `set`.
- Utworzyć `List<T>`, dodać obiekty do listy i rozumieć dane przechowywane tylko w pamięci.
- Wyjaśnić, czym jest walidacja, kiedy zwracamy `400`, do czego służy `Results` i dlaczego sprawdzenie pustej nazwy musi być pierwsze.
- Sprawdzić długość tekstu przez `.Length` i wiedzieć, że po zmianie kodu `dotnet run` trzeba zrestartować.

## Wskazówka na nową rozmowę

Na początku nowej rozmowy poproś asystenta: „Przeczytaj `postep-nauki.md` i kontynuuj naukę od miejsca, w którym skończyliśmy”. Plik nie musi zostać automatycznie odczytany przez nową sesję.