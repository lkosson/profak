# ProFak

ProFak to prosty, darmowy program do fakturowania; skierowany przede wszystkim do mikroprzedsiębiorstw i osób prowadzących jednoosobową działalność gospodarczą.

## Możliwości

 * Wystawianie faktur z VAT i bez, VAT marża, korygujących, proforma
 * Prowadzenie rejestru faktur zakupu/kosztowych
 * Podpinanie i przechowywanie załączników do faktur - skanów, umów, protokołów itp.
 * Rejestrowanie wpłat i przypomnienia o płatnościach
 * Generowanie JPK_VAT, JPK_FA
 * Obliczanie podatku dochodowego: liniowego, według skali i ryczałtu
 * Obliczanie składek zdrowotnych i społecznych
 * Prowadzenie i generowanie księgi przychodów i rozchodów
 * Prowadzenie i generowanie ewidencji przychodów
 * Integracja z białą listą rachunków VAT
 * Integracja z GUS
 * [Integracja z KSeF](/Materiały/ksef.md)
 * Wysyłka faktur e-mailem
 * [Własny wzór wydruku faktury](/Materiały/wydruki.md)
 * [Interfejs programistyczny dla zewnętrznych narzędzi](/Materiały/api.md)

## Poza zakresem projektu

 * Obsługa i rozliczanie magazynu
 * Obsługa kas i drukarek fiskalnych
 * Prowadzenie ksiąg handlowych
 * Ewidencja środków trwałych i amortyzacja
 * Obsługa kadr i umów cywilnoprawnych

## Instalacja

Aby zainstalować program, pobierz plik `ProFak.msi` ze [strony z najnowszą wersją](https://github.com/lkosson/profak/releases/latest/) i uruchom go.

Możesz też pobrać paczkę `ProFak.zip` i rozpakować ją w dowolnym miejscu. To rozwiązanie jest polecane jeśli chcesz trzymać program na pamięci przenośnej lub dysku sieciowym.

[Wersja na Linuksa](/Materiały/linux.md) jest dostępna jako archiwum `ProFak-X-linux.tar.gz` (wersja przenośna do rozpakowania w dowolnym miejscu), jako paczka `.deb` (dla Debiana, Ubuntu i pochodnych) i w [nieoficjalnych repozytoriach](https://mikolajq.github.io/profak-pakiety/).

Podczas pierwszego uruchomienia programu zostanie wyświetlone okno, w którym można wybrać miejsce, gdzie ma się znajdować baza danych. Jeśli nie wiesz co wybrać, pozostaw wybraną wartość domyślną.

## Wymagania techniczne

 * Wymagany Windows 7 lub nowszy albo [prawie dowolny Linux](/Materiały/linux.md), 1GB RAM, 200MB miejsca na dysku
 * Nie wymaga instalacji
 * Nie wymaga dostępu do internetu
 * Nie ma ograniczeń na liczbę wystawianych i przechowywanych faktur
 * Może być uruchamiany z udziału sieciowego
 * Korzysta z plikowej bazy dancyh SQLite

## Zrzuty ekranów

### Okno główne
![Główne okno programu ze spisem faktur w głównej części, hierarchicznym menu z lewej strony i przyciskami akcji z prawej strony ekranu. Kilka faktur w spisie jest podświetlonych. W bocznym panelu widoczne podsumowanie pozycji.](/Materiały/zrzut-faktury.png)

### Edycja faktury
![Okno edycji faktury sprzedaży. W dolnej części widoczny panel z zakładkami. Aktywna zakładka zawiera spis pozycji faktury.](/Materiały/zrzut-faktura.png)

### Podgląd wydruku
![Okno podglądu wydruku faktury sprzedażowej. Większość wydruku zajmuje tabelka ze specyfikacją towarów i usług wraz z cenami i ilościami.](/Materiały/zrzut-wydruk.png)

## Licencja

Licencja na korzystanie z programu jest bezpłatna i bezterminowa. W ramach licencji dozwolone jest powielanie i korzystanie z programu na dowolnej liczbie stanowisk. Program nie jest objęty gwarancją. Osoba korzystająca z programu ponosi pełną i wyłączną odpowiedzialność za dane przetwarzane przez program; w szczególności za poprawność wykonywanych obliczeń i ich zgodność z obowiązującymi przepisami fiskalnymi.

Dozwolone jest dystrybuowanie programu w niezmienionej postaci oraz modyfikowanie programu własny użytek.