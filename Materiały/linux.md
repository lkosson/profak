# Wersja dla Linuxa

Począwszy od wydania 1.18.2, ProFak jest dostępny także jako natywna aplikacja linuksowa z interfejsem użytkownika zbudowanym w Avalonia UI i wydrukami generowanymi przez Quest PDF, zamiast używanych w wersji windowsowej WinForms i Reporting Services. Funkcjonalnie wersje nie różnią się między sobą, choć mogą występować drobne rozbieżności w interfejsie użytkownika.

Wersja linuksowa powinna działać bez instalowania dodatkowych zależności na zdecydowanej większości desktopowych dystrybucji. Jakby jednak brakowało jakichś bibliotek, [oficjalne wymagania .NETa](https://learn.microsoft.com/en-us/dotnet/core/install/linux-debian?tabs=dotnet10#dependencies).

Na Arch Linuksie i dystrybucjach pochodnych program można zainstalować z AUR: [profak-bin](https://aur.archlinux.org/packages/profak-bin) (pakiet nieoficjalny). Dla innych dystrybucji sprawdź [stronę z nieoficjalnymi paczkami i repozytoriami](https://mikolajq.github.io/profak-pakiety/).

Ze względu na użycie innego mechanizmu generowania wydruków, [własne szablony RDLC](/Materiały/wydruki.md) nie działają w wersji linuksowej.

## Katalogi

Binarki programu są domyślnie instalowane w `/usr/lib/profak`. W zależności od wybranego umiejscowienia bazy danych, pliki trafiają do:
 - `~/.local/share/profak` - dla bazy danych tylko dla bieżącego użytkownika
 - `/var/lib/profak` - dla bazy danych wspólnej dla wszystkich użytkowników
 - `../data` - jeśli istnieje - dla wersji przenośnej
 - `./` - dla wersji przenośnej