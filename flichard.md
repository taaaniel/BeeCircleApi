# Fiszki

## 1. Czym jest backend?

**Odpowiedź:** Częścią aplikacji, która obsługuje żądania i wykonuje logikę po stronie serwera.

**Wyjaśnienie:** Backend może pobierać i zapisywać dane, sprawdzać uprawnienia oraz odsyłać odpowiedzi. Frontend wyświetla interfejs i komunikuje się z backendem przez sieć. W BeeCircle piszemy backend w C# z użyciem ASP.NET Core.

## 2. Czym jest API?

**Odpowiedź:** Zestawem zasad i punktów, przez które programy się komunikują.

**Wyjaśnienie:** Nasze API udostępnia adresy, na które klient może wysyłać żądania HTTP. Odpowiedź zawiera między innymi kod statusu i często dane w formacie JSON. Klient nie musi wiedzieć, jak API jest zaimplementowane wewnętrznie.

## 3. Czym jest endpoint?

**Odpowiedź:** Punktem API obsługującym określony rodzaj żądania pod określoną trasą.

**Wyjaśnienie:** Przykładem jest żądanie GET pod adresem `/api/health`. Sam adres nie wystarczy do pełnego opisu endpointu: znaczenie ma również metoda HTTP, np. GET lub POST. Endpoint definiuje, jaki kod ma obsłużyć pasujące żądanie.

## 4. Czym jest HTTP?

**Odpowiedź:** Protokołem wymiany żądań i odpowiedzi między klientem a serwerem.

**Wyjaśnienie:** Klient, np. przeglądarka, wysyła żądanie zawierające metodę i adres. Serwer odsyła odpowiedź z kodem statusu, nagłówkami i ewentualnie treścią. API BeeCircle korzysta z HTTP podczas lokalnego uruchamiania.

## 5. Co oznacza metoda GET?

**Odpowiedź:** Jest metodą HTTP używaną przede wszystkim do pobierania danych.

**Wyjaśnienie:** Przeglądarka wysyła GET, gdy otwierasz adres endpointu. Nasz GET `/api/health` zwraca informacje o stanie API. GET nie powinien służyć do zmieniania danych aplikacji.

## 6. Co oznacza kod HTTP 200?

**Odpowiedź:** Żądanie zostało pomyślnie obsłużone.

**Wyjaśnienie:** Kod statusu jest częścią odpowiedzi HTTP i informuje klienta o wyniku żądania. Dla naszego endpointu `TypedResults.Ok(...)` przygotowuje odpowiedź z kodem 200. Treść odpowiedzi i kod statusu to dwie różne części tej samej odpowiedzi.

## 7. Co oznacza kod HTTP 404?

**Odpowiedź:** Nie znaleziono żądanego zasobu lub pasującej trasy.

**Wyjaśnienie:** Po przeniesieniu endpointu pogodowego do grupy `/api` stara ścieżka `/weatherforecast` przestała do niego pasować. Żądanie pod nieistniejącą trasę zwykle otrzymuje 404. W innych sytuacjach API może również celowo użyć 404 dla nieznanego zasobu.

## 8. Czym jest JSON?

**Odpowiedź:** Tekstowym formatem wymiany danych między programami.

**Wyjaśnienie:** JSON może zawierać obiekty z nazwami pól i wartościami, np. `{"status":"ok"}`. Odpowiedź naszego API zawiera tekstowy `status` oraz `timestamp`. To nie jest kod C#: ASP.NET Core przekształca dane z C# na format zrozumiały dla klienta.

## 9. Czym jest serializacja?

**Odpowiedź:** Zamianą danych programu na format możliwy do przesłania lub zapisania.

**Wyjaśnienie:** W naszym API obiekt `HealthResponse` jest przekształcany na JSON wysyłany w odpowiedzi. Właściwości C# `Status` i `Timestamp` są domyślnie zapisywane jako `status` i `timestamp`. Proces odwrotny, czyli odczyt danych z formatu takiego jak JSON do obiektu, nazywa się deserializacją.

## 10. Czym jest kontrakt API?

**Odpowiedź:** Uzgodnionym opisem sposobu komunikacji klienta i serwera.

**Wyjaśnienie:** Kontrakt obejmuje m.in. adres, metodę HTTP, kody odpowiedzi i nazwy oraz typy pól JSON. W BeeCircle frontend oczekuje dla health wartości `"ok"` w polu `status`. Nawet poprawnie kompilujący się kod może złamać kontrakt, jeśli zwraca inne dane.

## 11. Czym jest .NET SDK?

**Odpowiedź:** Zestawem narzędzi do tworzenia i budowania aplikacji .NET.

**Wyjaśnienie:** SDK zawiera m.in. kompilator i narzędzie `dotnet`, którego używamy w terminalu. Pozwala tworzyć projekty z szablonów i uruchamiać polecenia takie jak `dotnet build`. Projekt celuje w .NET 10; dokumentacja zaleca SDK 10 LTS.

## 12. Czym różni się SDK od runtime?

**Odpowiedź:** SDK służy do tworzenia aplikacji, a runtime do ich uruchamiania.

**Wyjaśnienie:** SDK zawiera narzędzia potrzebne programiście, w tym kompilator. Runtime zapewnia środowisko potrzebne do wykonania aplikacji. Sama obecność runtime .NET 10 nie oznacza jeszcze, że zainstalowano SDK .NET 10.

## 13. Czym jest solution w .NET?

**Odpowiedź:** Plikiem grupującym projekty, które należą do jednego rozwiązania.

**Wyjaśnienie:** `BeeCircle.sln` wskazuje obecnie projekt API. Dzięki solution można budować kilka powiązanych projektów jednym poleceniem. Później możemy dołączyć do niej również projekt testów.

## 14. Co robi `dotnet build`?

**Odpowiedź:** Buduje projekt lub solution i zgłasza błędy kompilacji.

**Wyjaśnienie:** Kompilator sprawdza między innymi składnię i zgodność typów, a następnie tworzy wynik potrzebny do uruchomienia. Pomyślne budowanie nie dowodzi, że odpowiedź API spełnia kontrakt. Dlatego warto również sprawdzić działanie endpointu.

## 15. Co robi `dotnet run`?

**Odpowiedź:** Buduje w razie potrzeby i uruchamia aplikację .NET.

**Wyjaśnienie:** Dla naszego API polecenie może wskazywać projekt przez `--project` oraz profil uruchomienia przez `--launch-profile`. Po uruchomieniu terminal pokazuje informacje o starcie i adresie nasłuchiwania. Proces można zatrzymać w terminalu skrótem Ctrl+C.

## 16. Czym jest ASP.NET Core?

**Odpowiedź:** Frameworkiem .NET do tworzenia aplikacji internetowych i API.

**Wyjaśnienie:** Dostarcza narzędzia do obsługi HTTP, tras, konfiguracji i wielu innych zadań serwera. W BeeCircle korzystamy z niego do definiowania endpointów. Nasz projekt używa podejścia Minimal APIs.

## 17. Czym są Minimal APIs?

**Odpowiedź:** Sposobem definiowania endpointów ASP.NET Core bez konieczności tworzenia kontrolera dla każdego z nich.

**Wyjaśnienie:** Endpoint można zarejestrować bezpośrednio przez metody takie jak `MapGet`. Minimal APIs nadal korzystają z możliwości ASP.NET Core, np. dokumentacji i autoryzacji. Nazwa nie oznacza, że cała aplikacja musi być zapisana w jednym pliku.

## 18. Do czego służy `Program.cs`?

**Odpowiedź:** Jest punktem startowym i miejscem konfiguracji naszej aplikacji.

**Wyjaśnienie:** W tym pliku tworzony jest `builder`, konfigurowane są usługi i budowana aplikacja. Następnie rejestrujemy m.in. trasy HTTP. Gdy projekt urośnie, część definicji będzie można przenieść do osobnych plików.

## 19. Co robi `app.Run()`?

**Odpowiedź:** Uruchamia aplikację, aby mogła obsługiwać żądania.

**Wyjaśnienie:** Przed `app.Run()` konfigurujemy aplikację, w tym rejestrujemy endpointy. Podczas działania serwer oczekuje na żądania i przekazuje je do pasujących obsług. Wywołanie nie oznacza, że wszystkie funkcje endpointów wykonują się natychmiast.

## 20. Co robi `MapGroup("/api")`?

**Odpowiedź:** Tworzy grupę tras ze wspólnym prefiksem `/api`.

**Wyjaśnienie:** Endpoint `/health` dodany do tej grupy będzie dostępny pod `/api/health`. Grupie można też nadać wspólne ustawienia dla jej endpointów, np. wymagania autoryzacji. Sama grupa nie tworzy automatycznie endpointu obsługującego `/api`.

## 21. Co robi `MapGet`?

**Odpowiedź:** Rejestruje obsługę żądania HTTP GET dla wskazanej trasy.

**Wyjaśnienie:** Pierwszy argument wskazuje ścieżkę, a kolejny określa kod obsługujący żądanie. Dla `api.MapGet("/health", ...)` prefiks grupy daje pełny adres `/api/health`. Obsługa zostanie wywołana, gdy nadejdzie pasujące żądanie.

## 22. Co oznacza `() =>` w endpoincie?

**Odpowiedź:** Rozpoczyna zapis funkcji bez parametrów, czyli wyrażenia lambda.

**Wyjaśnienie:** Puste nawiasy oznaczają, że w tym przykładzie funkcja nie przyjmuje argumentów. Strzałka oddziela parametry od tego, co funkcja ma wykonać. Kod w klamrach endpointu uruchamia się przy obsłudze żądania, a nie tylko dlatego, że aplikacja się uruchomiła.

## 23. Czym jest zmienna?

**Odpowiedź:** Nazwanym miejscem w kodzie, przez które odwołujemy się do wartości.

**Wyjaśnienie:** W endpoincie `response` przechowuje obiekt przygotowany do zwrócenia klientowi. Nazwę zmiennej zapisujemy bez cudzysłowów; tekst, taki jak `"ok"`, zapisujemy w cudzysłowach. Zmiennej nie można odczytać przed jej zadeklarowaniem i przypisaniem wartości.

## 24. Co oznacza `var` w C#?

**Odpowiedź:** Kompilator ustala typ zmiennej na podstawie przypisywanej wartości.

**Wyjaśnienie:** Jeśli po `var` przypisujemy nowy obiekt `HealthResponse`, zmienna ma typ `HealthResponse`. `var` nie oznacza, że zmienna nie ma typu albo może później przyjąć dowolną wartość. Typ nadal jest sprawdzany podczas kompilacji.

## 25. Czym jest `record`?

**Odpowiedź:** Sposobem zdefiniowania typu danych, wygodnym do opisywania wartości.

**Wyjaśnienie:** Nasz `HealthResponse` opisuje odpowiedź z właściwościami `Status` i `Timestamp`. Z definicji typu można tworzyć konkretne obiekty z różnymi wartościami. Rekordy domyślnie porównują dane według wartości, co odróżnia ich typowe zachowanie od zwykłej klasy.

## 26. Co robi `new` przy tworzeniu obiektu?

**Odpowiedź:** Tworzy nową instancję wskazanego typu.

**Wyjaśnienie:** `HealthResponse` jest definicją typu, a `new HealthResponse(...)` tworzy konkretny obiekt. Do nawiasów przekazujemy wartości wymagane przez jego konstruktor, w odpowiedniej kolejności. W naszym przypadku są to tekst statusu i data z czasem.

## 27. Czym jest właściwość obiektu?

**Odpowiedź:** Nazwanym elementem danych dostępnym na obiekcie.

**Wyjaśnienie:** `Status` i `Timestamp` to właściwości obiektu `HealthResponse`. Zwyczajowo nazwy właściwości w C# zaczynają się wielką literą. W domyślnym JSON API pojawiają się one jako `status` i `timestamp`.

## 28. Czym jest DTO?

**Odpowiedź:** Obiektem opisującym dane przekazywane między częściami systemu.

**Wyjaśnienie:** Skrót DTO pochodzi od Data Transfer Object. `HealthResponse` jest DTO odpowiedzi: określa, jakie dane API wysyła klientowi. Dzięki osobnemu typowi łatwiej pilnować kontraktu i nie wysyłać przypadkowych danych wewnętrznych.

## 29. Co oznacza `DateTimeOffset.UtcNow`?

**Odpowiedź:** Pobiera aktualną datę i godzinę w UTC.

**Wyjaśnienie:** `DateTimeOffset` reprezentuje datę i czas wraz z przesunięciem względem UTC; nie jest tym samym co `TimeSpan`, który opisuje odstęp czasu. `UtcNow` jest odczytywane podczas wykonania kodu endpointu. W JSON zapis `+00:00` oznacza zerowe przesunięcie względem UTC.

## 30. Co robi `TypedResults.Ok(...)`?

**Odpowiedź:** Tworzy typowaną odpowiedź HTTP 200 z przekazanymi danymi.

**Wyjaśnienie:** Przekazujemy do niej obiekt, który ma znaleźć się w odpowiedzi. ASP.NET Core przygotowuje kod statusu oraz serializuje dane dla klienta. Typowany wynik pomaga też frameworkowi opisać odpowiedź endpointu w dokumentacji OpenAPI.

## 31. Czym jest DTO?

**Odpowiedź:** Obiektem opisującym dane przekazywane między częściami aplikacji lub systemu.

**Wyjaśnienie:** Skrót DTO oznacza Data Transfer Object. `HealthResponse` w `Features/Health/HealthResponse.cs` jest DTO odpowiedzi endpointu: opisuje dwa dane zwracane klientowi przez `/api/health`, czyli `Status` i `Timestamp`. DTO powinno przedstawiać kontrakt API, a nie wszystkie dane wewnętrzne aplikacji. ASP.NET Core serializuje jego właściwości do JSON, dlatego obiekt C# `HealthResponse("ok", ...)` staje się odpowiedzią z polami `status` i `timestamp`.

## 32. Czym jest przestrzeń nazw?

**Odpowiedź:** Nazwanym logicznym obszarem, który organizuje typy w kodzie.

**Wyjaśnienie:** Nasza linia `namespace BeeCircle.Api.Features.Health;` oznacza, że `HealthResponse` należy do obszaru o tej nazwie. Przestrzeń nazw pomaga uniknąć konfliktów, gdy różne części programu mają typy o takich samych nazwach. Nazwa zwykle odwzoruje strukturę projektu, ale sama obecność folderu nie zmienia automatycznie namespace: musimy go zapisać w kodzie.

## 33. Do czego służy `using`?

**Odpowiedź:** Pozwala używać typów z wskazanej przestrzeni nazw bez wpisywania jej pełnej nazwy za każdym razem.

**Wyjaśnienie:** `using BeeCircle.Api.Features.Health;` na początku `Program.cs` udostępnia typ `HealthResponse` z tej przestrzeni nazw. Dzięki temu można pisać `new HealthResponse(...)`, zamiast pełnego `new BeeCircle.Api.Features.Health.HealthResponse(...)`. `using` nie kopiuje i nie uruchamia pliku: informuje kompilator, gdzie ma szukać wymienionego typu.

## 34. Co oznacza `public record`?

**Odpowiedź:** Definiuje publiczny typ danych oparty na rekordzie.

**Wyjaśnienie:** `public` oznacza, że typ jest dostępny poza własną przestrzenią nazw i plikiem. W `HealthResponse` z [Features/Health/HealthResponse.cs](/src/BeeCircle.Api/Features/Health/HealthResponse.cs) rekord opisuje właściwości `Status` i `Timestamp`. Słowo `record` sprawia, że taki typ jest wygodny do przedstawiania danych. `Program.cs` może utworzyć instancję tego typu dzięki `using` i odpowiedniej dostępności `public`.

## 35. Po co dzielimy kod na foldery i osobne pliki?

**Odpowiedź:** Aby uporządkować odpowiedzialności i łatwiej znajdować oraz rozwijać elementy aplikacji.

**Wyjaśnienie:** `Features/Health` grupuje wszystko związane ze sprawdzaniem stanu API. `Program.cs` pozostaje miejscem konfiguracji i rejestracji endpointu, a `HealthResponse.cs` opisuje dane tej odpowiedzi. Taki podział nie zmienia adresu ani działania endpointu `/api/health`. Przy większej aplikacji pozwala pracować nad jednym obszarem bez mieszania wielu typów i tras w jednym pliku.

## 36. Czym jest OpenAPI?

**Odpowiedź:** Standardem opisującym API: jego adresy, metody, parametry i odpowiedzi.

**Wyjaśnienie:** Dokument OpenAPI, np. `/openapi/v1.json`, jest treścią JSON opisującą API. W naszym projekcie ASP.NET Core generuje go z zarejestrowanych endpointów i typów odpowiedzi. OpenAPI nie jest sam interfejsem graficznym i nie musi pokazywać przycisków ani formularzy.

## 37. Czym jest Swagger UI?

**Odpowiedź:** Graficznym interfejsem przeglądającym i testującym API na podstawie dokumentu OpenAPI.

**Wyjaśnienie:** Swagger UI odczytuje dokument OpenAPI i pokazuje np. endpoint `/api/health`, metodę GET, schemat odpowiedzi oraz przycisk pozwalający wysłać żądanie. Do używania Swaggera można dodać pakiet Swashbuckle i skonfigurować go tylko w środowisku Development.

## 38. Czym różni się OpenAPI od Swaggera i Scalar?

**Odpowiedź:** OpenAPI opisuje API, a Swagger UI i Scalar to narzędzia graficzne prezentujące ten opis.

**Wyjaśnienie:** Dokument OpenAPI to format danych i źródło prawdy dla narzędzi. Swagger UI i Scalar mogą korzystać z tego samego dokumentu, ale pokazują go inaczej. Swagger UI jest bardziej znanym rozwiązaniem, a Scalar jest nowoczesnym interfejsem do OpenAPI. W tym projekcie oba podejścia są możliwe; nauczeniowo można zacząć od Swagger UI.

## 39. Co robi polecenie `dotnet add package`?

**Odpowiedź:** Dodaje bibliotekę zewnętrzną do projektu i zapisuje ją jako `PackageReference`.

**Wyjaśnienie:** Polecenie `dotnet add src/BeeCircle.Api/BeeCircle.Api.csproj package Swashbuckle.AspNetCore` pobrało bibliotekę Swashbuckle i dopisało do `BeeCircle.Api.csproj` pakiet o wersji `11.0.1`. Dzięki temu projekt może używać klas i rozszerzeń dostarczanych przez ten pakiet. Sama obecność pakietu nie uruchamia jeszcze Swagger UI.

## 40. Co robi `builder.Services.AddSwaggerGen()`?

**Odpowiedź:** Rejestruje w kontenerze usług generator dokumentacji Swagger/OpenAPI.

**Wyjaśnienie:** Ta linia została dodana przed `builder.Build()`, ponieważ usługi muszą zostać zarejestrowane przed utworzeniem aplikacji. `AddSwaggerGen()` przygotowuje Swashbuckle do tworzenia dokumentacji na podstawie endpointów i modeli. Nie utworzyło to jeszcze strony Swagger UI; do tego w bloku Development potrzeba dodatkowo skonfigurować middleware i przekazać mu adres dokumentu OpenAPI.

## 41. Co oznacza konflikt `NU1107` przy pakietach NuGet?

**Odpowiedź:** Różne biblioteki wymagają niezgodnych wersji tej samej zależności.

**Wyjaśnienie:** W tym projekcie `Microsoft.AspNetCore.OpenApi 10.0.14` wymaga `Microsoft.OpenApi` w wersji starszej niż 3, natomiast `Swashbuckle.AspNetCore 11.0.1` wymaga `Microsoft.OpenApi` co najmniej 3.11.0. NuGet nie może spełnić jednocześnie obu ograniczeń, więc restore i build kończą się błędem, a metody takie jak `AddSwaggerGen`, `UseSwagger` i `UseSwaggerUI` nie są dostępne. Naprawiono to, zmieniając Swashbuckle na zgodną wersję `10.0.1`.

## 42. Do czego służą `UseSwagger` i `UseSwaggerUI`?

**Odpowiedź:** Udostępniają dokumentację Swagger i jej graficzny interfejs w pipeline aplikacji.

**Wyjaśnienie:** `app.UseSwagger()` dodaje middleware serwujące dokument OpenAPI, zwykle pod `/swagger/v1/swagger.json`. `app.UseSwaggerUI()` dodaje stronę interfejsu, którą otwieramy np. pod `/swagger`. Obie linie znajdują się w bloku `app.Environment.IsDevelopment()`, dlatego Swagger nie jest udostępniany poza środowiskiem deweloperskim.

## 43. Czym jest `public`?

**Odpowiedź:** Dostępem pozwalającym używać klasy lub jej elementów poza klasą i zwykle poza tą przestrzenią nazw.

**Wyjaśnienie:** W [Circle.cs](src/BeeCircle.Api/Features/Circles/Circle.cs) właściwość `public int Id` jest dostępna dla innych klas i modułów. Bez `public` element ma domyślnie zakres prywatny i jest dostępny tylko wewnątrz tej samej klasy. Namespace również ogranicza organizację typów, ale nie zastępuje określenia dostępu `public`.

## 44. Czym różni się klasa od rekordu?

**Odpowiedź:** Klasa jest elastycznym typem obiektów, a rekord jest typem szczególnie wygodnym do reprezentowania danych według wartości.

**Wyjaśnienie:** Nasza klasa `Circle` może przechowywać dane i mieć później metody oraz zmieniane właściwości. Rekord `HealthResponse` jest także typem obiektowym, ale ma skrócony zapis i domyślnie porównuje obiekty według ich danych. Dla edytowalnej encji koła klasyczny `class` jest obecnie prosty i odpowiedni. DTO nadal można tworzyć jako rekordy, bo opisują dane odpowiedzi lub żądania.

## 45. Co oznacza `get` i `set` we właściwości klasy?

**Odpowiedź:** `get` pozwala odczytać wartość właściwości, a `set` pozwala ją zmienić.

**Wyjaśnienie:** W `public int Id { get; set; }` właściwość `Id` jest dostępna poza klasą. Kod może odczytać `circle.Id` i przypisać nowe `circle.Id = 10`. Brak `set` tworzyłby właściwość tylko do odczytu. Wartość początkowa `string.Empty` na właściwościach tekstowych zabezpiecza przed brakiem przypisanej wartości.

## 46. Do czego służy `List<T>`?

**Odpowiedź:** Przechowuje uporządkowaną kolekcję obiektów tego samego typu w pamięci aplikacji.

**Wyjaśnienie:** `List<Circle>` przechowuje koła klasy `Circle`. Lista może być przeglądana, wyszukiwana i poszerzana. Obecne przykładowe koła istnieją tylko do czasu zatrzymania procesu aplikacji. Po restarcie lista wraca do stanu zdefiniowanego w `Program.cs`, dopóki nie zostanie podłączona trwała baza danych.

## 47. Jak działa `GET /api/circles/{id}`?

**Odpowiedź:** Pobiera identyfikator `id` z adresu i zwraca pasujące koło albo informację o braku zasobu.

**Wyjaśnienie:** `FirstOrDefault(c => c.Id == id)` przeszukuje listę i zwraca pierwsze koło o zgodnym `Id` albo `null`. W `if (circle is null)` sprawdzamy brak wyniku i zwracamy `404 Not Found`. Gdy znaleziono koło, `200 OK` zwraca jego dane w JSON. `/api/circles/abc` może zostać odrzucone jako `400 Bad Request`, ponieważ `id` został zadeklarowany jako `int` i tekst nie może zostać przekonwertowany na liczbę.

## 48. Czym są kody 200, 400 i 404?

**Odpowiedź:** To kody HTTP opisujące sukces, błędne dane wejściowe i brak zasobu.

**Wyjaśnienie:** `200 OK` oznacza, że endpoint pomyślnie zwrócił istniejące dane. `400 Bad Request` oznacza, że parametry żądania są niepoprawne, np. tekst `abc` nie pasuje do parametru `int`. `404 Not Found` oznacza, że żądanie jest poprawnie sformułowane, ale zasób o takim identyfikatorze nie istnieje. Koło o `Id = 4` nie występuje na przykładowej liście, dlatego `/api/circles/4` zwraca `404`.

## 44. Czym różnią się `get` i `set`?

**Odpowiedź:** `get` pozwala odczytać wartość właściwości, a `set` pozwala ją zmienić.

**Wyjaśnienie:** Właściwość `public string Name { get; set; } = string.Empty;` ma dwa operacje: odczyt przez `Name` i zapis przez przypisanie wartości do `Name`. `string.Empty` oznacza pusty tekst `""` jako wartość początkową. Dzięki temu kompilator widzi, że właściwość nie ma pozostać niezainicjalizowana jako `null`.

## 45. Czym różni się klasa od rekordu?

**Odpowiedź:** Klasa jest ogólnym typem z metodami i zmiennymi danymi, a rekord jest skróconym typem wygodnym do przedstawiania danych.

**Wyjaśnienie:** Nasza klasa `Circle` ma właściwości `Id`, `Name` i `Description`, które można później zmieniać. Rekord, np. `public record Circle(int Id, string Name, string Description);`, jest dobry głównie dla obiektów danych przekazywanych w konstruktorze i porównywanych według wartości. Na tym etapie model koła jako klasa jest dobrym wyborem, bo jego właściwości mogą być edytowane i później rozbudowywane o logikę.

## 46. Czym jest `List<T>`?

**Odpowiedź:** Kolekcją przechowującą uporządkowaną listę elementów określonego typu.

**Wyjaśnienie:** `List<Circle>` może przechowywać tylko obiekty typu `Circle`. W naszym `var circles = new List<Circle>` lista zawiera dwa obiekty kół. Można do niej dodawać i usuwać elementy oraz odczytywać je po indeksie lub za pomocą pętli. ASP.NET Core serializuje całą listę do tablicy JSON.

## 47. Co oznacza dane przechowywane w pamięci?

**Odpowiedź:** Dane istnieją tylko podczas działania procesu aplikacji i mogą zniknąć po jej restarcie.

**Wyjaśnienie:** Nasza lista `circles` jest utworzona po uruchomieniu programu i nie jest zapisana w bazie danych ani na dysku. Reaplikowanie zmian po restarcie przywraca początkową listę dwóch kół. Dane w pamięci są wygodne do pierwszych ćwiczeń, ale nie zapewniają trwałości, wspólnej pamięci dla wielu instancji API ani pełnego bezpieczeństwa zmian.
## 48. Do czego służy POST w API?

**Odpowiedź:** Zwykle tworzy nowy zasób i zmienia stan serwera.

**Wyjaśnienie:** `GET /api/circles` tylko odczytuje dane, natomiast `POST /api/circles` tworzy nowe koło i dodaje je do listy. Ostatnie koło istnieje tylko w pamięci procesu. Po restarcie programu lista wraca do początkowych elementów.

## 49. Co robi `CreateCircleRequest`?

**Odpowiedź:** Opisuje dokładnie dane, które klient może wysłać podczas tworzenia koła.

**Wyjaśnienie:** Obecny typ jest klasyczną klasą `public sealed class` z właściwościami `Name` i `Description`. W tym projekcie jest to DTO wejściowe. ASP.NET Core odczytuje JSON z żądania i tworzy obiekt `CreateCircleRequest`, tak aby endpoint dostał dane już w postaci C#. Klient nie wysyła `Id`; identyfikator nadaje backend.

## 50. Co oznacza `sealed`?

**Odpowiedź:** Zabrania dziedziczenia po tej klasie.

**Wyjaśnienie:** `public sealed class CreateCircleRequest` oznacza, że żadna inna klasa nie może użyć `CreateCircleRequest` jako swojej klasy bazowej. Dzięki temu typ ma prosty, zamknięty model danych. Nie oznacza to, że obiekt jest niezmienny ani że jego właściwości nie mogą być zmienione.

## 51. Czym różni się klasa od rekordu?

**Odpowiedź:** Klasa jest ogólnym typem obiektów, a rekord jest skróconym typem zorientowanym na porównywanie i przedstawianie danych według wartości.

**Wyjaśnienie:** Rzeczywista analogia: klasa `Circle` to opis samochodu z kilkoma zmiennymi informacjami i możliwościami działania. Rekord `CreateCircleRequest` to formularz danych; interesują nas przede wszystkim wartości pól formularza. Oba mogą mieć właściwości i być obiektem w pamięci. Klasa zwykle pełni szersze role i może być dziedziczona, jeśli nie ma `sealed`. Rekord domyślnie ma wygodne porównywanie według wartości i skrócony zapis konstruktora.

## 52. Czym różni się DTO od encji domenowej?

**Odpowiedź:** DTO opisuje dane żądania lub odpowiedzi, a encja reprezentuje ważny obiekt w aplikacji lub w bazie.

**Wyjaśnienie:** `CreateCircleRequest` informuje: „klient może wysłać nazwę i opis”. `Circle` reprezentuje rzeczywiste koło i zawiera m.in. `Id`. Oddzielenie ich chroni przed publikowaniem lub przyjmowaniem całych danych wewnętrznych. Gdyby później dodano pola tylko dla administratora, frontend nadal nie powinien automatycznie ich przesyłać ani otrzymywać.

## 53. Jak działa POST tworzenia koła?

**Odpowiedź:** ASP.NET deserializuje JSON, endpoint tworzy `Circle`, nadaje `Id`, dodaje obiekt do listy i zwraca `201 Created`.

**Wyjaśnienie:** Żądanie JSON trafia do parametru `CreateCircleRequest request`. Wyrażenie `circles.Max(c => c.Id) + 1` znajduje największy identyfikator i podnosi go o jeden. `new Circle` tworzy obiekt, a `circles.Add(newCircle)` zapisuje go w listy. `Results.Created(...)` zwraca kod `201` i adres nowego zasobu, np. `/api/circles/3`, oraz dane nowego koła. Po restarcie aplikacji lista powraca do stanu początkowego.

## 54. Co robi deserializacja?

**Odpowiedź:** Zamienia tekst JSON na obiekt C# dostępny w endpointcie.

**Wyjaśnienie:** Przykładowy JSON `{"name":"Circle 3","description":"Opis"}` jest zamieniany przez ASP.NET Core na obiekt `CreateCircleRequest`. Nazwy JSON są mapowane na właściwości `Name` i `Description`. Proces odwrotny, kiedy obiekt `Circle` zamieniamy na JSON w odpowiedzi, nazywa się serializacją.

## 55. Do czego służy kod 201 Created?

**Odpowiedź:** Oznacza pomyślne utworzenie nowego zasobu i często podaje adres tego zasobu.

**Wyjaśnienie:** Twój endpoint używa `Results.Created(...)`, więc odpowiada kodem `201`. Odpowiedź może zawierać nowy obiekt `Circle`, a również nagłówek `Location` wskazujący `/api/circles/{Id}`. Kod `200 OK` byłby poprawny dla zwykłego odczytu lub ogólnego sukcesu, natomiast `201` dokładniej opisuje utworzenie zasobu.

## 56. Czym różni się `PUT` od `PATCH`?

**Odpowiedź:** `PUT` zastępuje pełną reprezentację zasobu, a `PATCH` zmienia tylko wskazane pola.

**Wyjaśnienie:** `PUT /api/circles/1` zwykle oznacza, że klient przesłał kompletny nowy stan koła. `PATCH /api/circles/1` może przesłać tylko `{ "description": "Nowy opis" }` i zostawić nazwę bez zmian. Nasz aktualnie działający endpoint częściowej aktualizacji powinien używać `PATCH`.

## 57. Co oznacza `string?`?

**Odpowiedź:** Właściwość może zawierać tekst albo wartość `null`.

**Wyjaśnienie:** `public string? Name { get; set; }` oznacza, że JSON bez pola `name` może zostawić `Name` jako `null`. Gdyby napisano tylko `string Name`, kompilator uznał, że właściwość nie może być `null`, a dla częściowego PATCH byłoby to nieprecyzyjne.

## 58. Do czego służy `is not null`?

**Odpowiedź:** Sprawdza, że zmienna lub właściwość zawiera wartość i nie jest `null`.

**Wyjaśnienie:** Kod `if (request.Name is not null)` wykonuje zmianę nazwy tylko wtedy, gdy klient przekazał wartość pola `name`. Gdy pole zostanie pominięte, `Name` pozostaje `null` i nazwa istniejącego koła nie zostanie zmieniona.

## 59. Jak działa częściowy `PATCH` koła?

**Odpowiedź:** Wysyła tylko pola do zmiany, a endpoint aktualizuje je jedno po drugim bez wyzerowania pozostałych.

**Wyjaśnienie:** JSON zawierający tylko `description` powoduje `request.Description` ustawiony na nowy opis i `request.Name` ustawiony na `null`. Endpoint sprawdza każde pole osobno i zmienia tylko nie-nullową wartość. Dzięki temu nazwa koła pozostaje oryginalna, a opis jest aktualizowany.

## 60. Jakie są najczęstsze metody HTTP?

**Odpowiedź:** `GET`, `POST`, `PUT`, `PATCH` i `DELETE` opisują najczęstsze działania na zasobach.

**Wyjaśnienie:** `GET` odczytuje zasób, `POST` zwykle tworzy nowy zasób, `PUT` zastępuje całą reprezentację zasobu, `PATCH` częściowo go zmienia, a `DELETE` usuwa zasób. Metody nie są wymuszone przez nazwę adresu, ale są częścią umowy API i powinny być spójnie interpretowane przez backend i frontend.

## 61. Co oznacza kod 400 Bad Request?

**Odpowiedź:** Serwer odrzucił żądanie, ponieważ jego dane lub parametr były niepoprawne.

**Wyjaśnienie:** Przykładem jest `GET /api/circles/abc`, gdy endpoint oczekuje liczby `int`. Serwer nie może zinterpretować parametru i zwykle zwraca `400`. Kod `400` jest też typowy dla błędnej walidacji JSON, pustych wymaganych pól lub niepoprawnych wartości biznesowych.

## 62. Co oznacza kod 401 Unauthorized?

**Odpowiedź:** Żądanie nie zawierało poprawnych danych potwierdzających tożsamość użytkownika.

**Wyjaśnienie:** Zwykle oznacza brak lub nieważność tokenu uwierzytelniającego. W BeeCircle pojawi się to później przy endpointach wymagających zalogowanego użytkownika. `401` mówi o tożsamości, a nie o braku prawa do konkretnej operacji.

## 63. Co oznacza kod 403 Forbidden?

**Odpowiedź:** Użytkownik jest znany serwerowi, ale nie ma prawa wykonać tej operacji.

**Wyjaśnienie:** Przykładem będzie członek koła próbujący usunąć koło bez wymaganej roli. To inne niż `401`: tożsamość może być poprawna, ale uprawnienie jest niewystarczające. W przyszłości BeeCircle musi sprawdzać zarówno użytkownika, jak i rolę w konkretnym kole.

## 64. Co oznacza kod 404 Not Found?

**Odpowiedź:** Żądany zasób lub trasa nie istnieje.

**Wyjaśnienie:** `/api/circles/4` zwraca `404`, gdy lista nie zawiera koła o `Id = 4`. `404` może też oznaczać, że adres lub metoda nie pasują do żadnego endpointu. Nie oznacza niepoprawnego typu identyfikatora: błędny tekst zamiast liczby jest zwykle `400`.

## 65. Co oznacza kod 200 OK?

**Odpowiedź:** Żądanie zakończyło się sukcesem i serwer zwraca wynik.

**Wyjaśnienie:** To typowy wynik dla `GET`, ale może również oznaczać sukces `PUT` lub `PATCH`. W naszym API `200` zwraca znaleziony zasób albo zaktualizowaną encję `Circle`.

## 66. Co oznacza kod 201 Created?

**Odpowiedź:** Serwer utworzył nowy zasób.

**Wyjaśnienie:** To typowy wynik `POST`. Nasz endpoint zwraca `201` oraz adres `/api/circles/{Id}` i dane nowego koła. Powinien być używany, gdy nowy zasób rzeczywiście został utworzony.

## 67. Co oznacza kod 204 No Content?

**Odpowiedź:** Operacja zakończyła się sukcesem, ale odpowiedź nie zawiera treści.

**Wyjaśnienie:** Jest naturalnym wynikiem wielu operacji `DELETE`, gdy nie trzeba zwracać usuniętego obiektu. Klient otrzymuje kod `204`, ale zwykle odpowiedź ma pustą treść. W naszym API można później użyć `204` po pomyślnym usunięciu koła, a `404`, gdy koła nie ma.

## 68. Co oznacza kod 409 Conflict?

**Odpowiedź:** Żądanie konfliktuje z aktualnym stanem zasobu.

**Wyjaśnienie:** Przykładem może być próba utworzenia koła o nazwie, która musi być unikalna, albo zaprzeczenie aktualnej wersji danych. Nie oznacza niepoprawnego typu danych ani braku zasobu. Te sytuacje warto rozróżniać od `400` i `404`.

## 69. Co oznacza kod 422 Unprocessable Entity?

**Odpowiedź:** Dane mają poprawny format, ale nie spełniają reguł walidacji biznesowej.

**Wyjaśnienie:** JSON może być poprawny, ale nazwa może być zbyt krótka albo nie można wykonać operacji. W nowoczesnym API częściej używa się `400` lub `Problem Details 422`, zależnie od przyjętej konwencji. Weźmiemy ją pod uwagę dopiero po ustaleniu kontraktu API BeeCircle.

## 70. Co oznacza kod 500 Internal Server Error?

**Odpowiedź:** Serwer napotkał nieoczekiwany błąd we własnym działaniu.

**Wyjaśnienie:** `500` nie oznacza błędnego parametru wysłanego przez klienta. Może oznaczać wyjątek, brak bazy lub konfiguracji. Wyjątki nie powinny być zwracane klientowi bezpośrednio jako szczegóły implementacji. Backend powinien prowadzić logi i odsyłać kontrolowane `500` lub odpowiedni problem details.

## 71. Czym jest walidacja danych wejściowych?

**Odpowiedź:** Sprawdzaniem po stronie serwera, czy dane od klienta spełniają reguły, zanim zostaną użyte lub zapisane.

**Wyjaśnienie:** Klient, np. frontend albo Swagger, może wysłać cokolwiek: pustą nazwę, same spacje, zbyt długi tekst lub `null`. Serwer nie może ufać, że ktoś już te dane sprawdził. W `POST /api/circles` sprawdzamy `request.Name` przed utworzeniem koła, więc niepoprawne dane nie trafiają do listy.

## 72. Jaki kod i odpowiedź zwracamy, gdy dane od klienta są błędne?

**Odpowiedź:** `400 Bad Request` z krótkim komunikatem, co jest nie tak.

**Wyjaśnienie:** `400` oznacza: żądanie jest błędne, popraw dane i wyślij je jeszcze raz. W kodzie piszemy `return Results.BadRequest("Name is required.");`. Komunikat pomaga klientowi zrozumieć błąd. `return` kończy funkcję, więc dalsze linie, np. dodanie do listy i `201`, w ogóle się nie wykonują.

## 73. Czym jest `Results` w ASP.NET Core?

**Odpowiedź:** Klasą z gotowymi metodami, które tworzą odpowiedzi HTTP z określonym kodem statusu.

**Wyjaśnienie:** `Results.Ok(x)` daje 200, `Results.Created(adres, x)` daje 201, `Results.BadRequest("...")` daje 400, a `Results.NotFound()` daje 404. `TypedResults` robi to samo, ale zwraca dokładniejszy typ, który lepiej opisuje odpowiedź w Swaggerze. Na początku nauki można traktować je jako to samo.

## 74. Jak sprawdzić długość tekstu w C#?

**Odpowiedź:** Właściwością `.Length`, np. `request.Name.Length`.

**Wyjaśnienie:** `Length` zwraca liczbę znaków jako `int`, razem ze spacjami, więc `"ab c"` ma długość 4. Można ją porównać z limitem: `if (request.Name.Length > 100)`. Uwaga: dla `null` użycie `.Length` kończy się błędem, dlatego najpierw sprawdzamy, czy tekst nie jest pusty.

## 75. Co robi `string.IsNullOrWhiteSpace(tekst)`?

**Odpowiedź:** Zwraca `true`, gdy tekst jest `null`, pusty lub składa się tylko z białych znaków, np. spacji.

**Wyjaśnienie:** To najprostszy sposób, by sprawdzić, czy wymagane pole zostało naprawdę wypełnione. Samo porównanie `Name == ""` nie wykryłoby `null` ani nazwy `"   "`. W naszym `POST` ta metoda odrzuca pustą nazwę komunikatem `Name is required.`.

## 76. Dlaczego sprawdzenie pustej nazwy musi być pierwsze?

**Odpowiedź:** Bo kolejne sprawdzenia, np. `Name[0]` lub `Name.Length`, zakończyłyby się błędem dla pustego lub `null` tekstu.

**Wyjaśnienie:** Pusty tekst nie ma żadnego znaku, więc `Name[0]` nie ma czego zwrócić. Skończyłoby się to wyjątkiem i kodem `500 Internal Server Error` zamiast czytelnego `400`. Kolejność walidacji ma więc znaczenie: najpierw sprawdzamy, czy wartość w ogóle istnieje, dopiero potem jej szczegóły.

## 77. Dlaczego walidujemy `request`, zanim utworzymy `newCircle`?

**Odpowiedź:** Bo nie ma sensu budować obiektu, który za chwilę odrzucimy, a przed utworzeniem `newCircle` jeszcze nie istnieje.

**Wyjaśnienie:** Sprawdzamy to, co przysłał klient, czyli `request.Name`. Gdy dane są złe, kończymy funkcję przez `return Results.BadRequest(...)`. Dopiero poprawne dane przechodzą do `new Circle`, dodania do listy i odpowiedzi `201`.

## 78. Dlaczego po zmianie kodu aplikacja uruchomiona przez `dotnet run` nie zmienia zachowania?

**Odpowiedź:** Bo `dotnet run` buduje program raz przy starcie i nie obserwuje późniejszych zmian w plikach.

**Wyjaśnienie:** Po zapisaniu zmian trzeba zatrzymać aplikację (Ctrl+C) i uruchomić ją ponownie. Wtedy `dotnet run` zbuduje nową wersję. Komenda `dotnet watch` sama przebudowuje i restartuje aplikację po każdej zapisanej zmianie. Jeśli Swagger zachowuje się po staremu, zwykle działa stara wersja programu.
