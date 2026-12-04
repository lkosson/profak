using ProFak.DB;
using System.Data;
using System.Diagnostics;

namespace ProFak.UI;

partial class FakturaEdytor : Edytor<Faktura>
{
	private const string DymekKursu = "Pobierz kurs z NBP";
	// Data sprzedaży, dla której kurs waluty na fakturze uznajemy za aktualny (null do czasu RekordGotowy)
	private DateTime? dataSprzedazyKursu;
	// Waluta faktury po wczytaniu rekordu (null do czasu RekordGotowy). Porównywana dopiero przy zapisie -
	// słownik walut zgłasza w trakcie edycji także wartości chwilowe (np. pierwszą pozycję listy przy
	// tworzeniu uchwytu kontrolki w WinForms), więc zdarzenia nie mówią, czy użytkownik zmienił walutę.
	private Ref<Waluta>? walutaPoczatkowa;
	private bool czyNowaFaktura;
	private decimal kursPoczatkowy;

	private readonly TText labelRodzaj;
	private readonly TTextBox textBoxNumer;
	private readonly TTextBox textBoxDaneSprzedawcy;
	private readonly TTextBox textBoxDaneNabywcy;
	private readonly TTextBox textBoxRachunekBankowy;
	private readonly TButton buttonRachunek;
	private readonly TSuggestBox comboBoxSposobPlatnosci;
	private readonly TButton buttonSprzedawca;
	private readonly TButton buttonNabywca;
	private readonly TButton buttonSposobPlatnosci;
	private readonly TSuggestBox comboBoxNIPSprzedawcy;
	private readonly TSuggestBox comboBoxNIPNabywcy;
	private readonly TSuggestBox comboBoxNazwaSprzedawcy;
	private readonly TComboBox comboBoxWaluta;
	private readonly TSuggestBox comboBoxNazwaNabywcy;
	private readonly TButton buttonWaluta;
	private readonly TNumericUpDown numericUpDownNetto;
	private readonly TNumericUpDown numericUpDownVat;
	private readonly TNumericUpDown numericUpDownBrutto;
	private readonly TTextBox textBoxUwagiPubliczne;
	private readonly TTextBox textBoxUwagiWewnetrzne;
	private readonly TCheckBox checkBoxTP;
	private readonly TSuggestBox comboBoxProcentKosztow;
	private readonly TSuggestBox comboBoxProcentVat;
	private readonly TButton buttonNowySprzedawca;
	private readonly TButton buttonNowyNabywca;
	private readonly TCheckBox checkBoxZakupSrodkowTrwalych;
	private readonly TCheckBox checkBoxWDT;
	private readonly TCheckBox checkBoxWNT;
	private readonly TTextBox textBoxOpisZdarzenia;
	private readonly TTextBox textBoxNumerKSeF;
	private readonly TTextBox textBoxKSeFXML;
	private readonly TDatePicker dateTimePickerDataWystawienia;
	private readonly TDatePicker dateTimePickerDataSprzedazy;
	private readonly TDatePicker dateTimePickerDataWprowadzenia;
	private readonly TDatePicker dateTimePickerTerminPlatnosci;
	private readonly TNumericUpDown numericUpDownKurs;
	private readonly TButton buttonKurs;
	private readonly TComboBox comboBoxProceduraMarzy;
	private readonly TComboBox comboBoxSkutekKorekty;
	private readonly TCheckBox checkBoxReczneKwoty;
	private readonly TLinkLabel linkLabelUwagiPomoc;
	private readonly TTextBox textBoxNazwaBanku;
	private readonly TTextBox textBoxDataKSeF;
	private readonly TButton buttonDropDownKSeF;
	private readonly TMenuItem menuKSeFZapiszXML;
	private readonly TMenuItem menuKSeFZapiszWizualizacje;
	private readonly TMenuItem menuKSeFKopiujOdnosnik;
	private readonly TMenuItem menuKSeFOtworzOdnosnik;
	private readonly TMenuItem menuKSeFGenerujXML;
	private readonly Zakladki zakladki;
	private readonly TTabPage tabPagePodatki;
	private readonly TTabPage tabPageKSeF;

	private readonly SpisZAkcjami<Wplata, WplataSpis> wplaty;
	private readonly SpisZAkcjami<PozycjaFaktury, PozycjaFakturySpis> pozycjeFaktury;
	private readonly SpisZAkcjami<Plik, PlikSpis> pliki;
	private readonly SpisZAkcjami<DodatkowyPodmiot, DodatkowyPodmiotSpis> dodatkowePodmioty;

	private Slownik<Kontrahent> slownikNabywcaNazwa = default!;
	private Slownik<Kontrahent> slownikNabywcaNIP = default!;
	private Slownik<Kontrahent> slownikSprzedawcaNazwa = default!;
	private Slownik<Kontrahent> slownikSprzedawcaNIP = default!;

	public virtual bool CzySprzedaz => true;

	public FakturaEdytor()
	{
		labelRodzaj = Kontrolki.Text("");
		textBoxNumer = Kontrolki.TextBox();
		textBoxDaneSprzedawcy = Kontrolki.TextArea(3);
		textBoxDaneNabywcy = Kontrolki.TextArea(3);
		textBoxRachunekBankowy = Kontrolki.TextBox();
		buttonRachunek = Kontrolki.ButtonSlownik(WybierzRachunek);
		comboBoxSposobPlatnosci = Kontrolki.SuggestBox();
		buttonSprzedawca = Kontrolki.ButtonSlownik();
		buttonNowySprzedawca = Kontrolki.ButtonDodaj(NowySprzedawca);
		buttonNabywca = Kontrolki.ButtonSlownik();
		buttonNowyNabywca = Kontrolki.ButtonDodaj(NowyNabywca);
		buttonSposobPlatnosci = Kontrolki.ButtonSlownik();
		comboBoxNIPSprzedawcy = Kontrolki.SuggestBox();
		comboBoxNIPNabywcy = Kontrolki.SuggestBox();
		comboBoxNazwaSprzedawcy = Kontrolki.SuggestBox();
		comboBoxNazwaNabywcy = Kontrolki.SuggestBox();
		comboBoxWaluta = Kontrolki.DropDownList(szerokosc: 70);
		buttonWaluta = Kontrolki.ButtonSlownik();
		numericUpDownNetto = Kontrolki.NumericUpDown();
		numericUpDownVat = Kontrolki.NumericUpDown();
		numericUpDownBrutto = Kontrolki.NumericUpDown();
		textBoxUwagiPubliczne = Kontrolki.TextArea();
		textBoxUwagiWewnetrzne = Kontrolki.TextArea();
		checkBoxTP = Kontrolki.CheckBox("Podmiot powiązany");
		comboBoxProcentKosztow = Kontrolki.SuggestBox(["100%", "75%", "20%", "0%"]);
		comboBoxProcentVat = Kontrolki.SuggestBox(["100%", "50%", "0%"]);
		checkBoxZakupSrodkowTrwalych = Kontrolki.CheckBox("Zakup środków trwałych");
		checkBoxWDT = Kontrolki.CheckBox("WDT");
		checkBoxWNT = Kontrolki.CheckBox("WNT");
		textBoxOpisZdarzenia = Kontrolki.TextBox();
		textBoxNumerKSeF = Kontrolki.TextBox(szerokosc: 220);
		textBoxDataKSeF = Kontrolki.TextBox();
		textBoxKSeFXML = Kontrolki.TextArea(proporcjonalna: false);
		dateTimePickerDataWystawienia = Kontrolki.DatePicker();
		dateTimePickerDataSprzedazy = Kontrolki.DatePicker();
		dateTimePickerDataWprowadzenia = Kontrolki.DatePicker();
		dateTimePickerTerminPlatnosci = Kontrolki.DatePicker();
		numericUpDownKurs = Kontrolki.NumericUpDown(poPrzecinku: 4, szerokosc: 70);
		buttonKurs = Kontrolki.Button("NBP", PobierzKurs);
		comboBoxProceduraMarzy = Kontrolki.DropDownList();
		comboBoxSkutekKorekty = Kontrolki.DropDownList();
		checkBoxReczneKwoty = Kontrolki.CheckBox("Kwota \"razem\" ustawiona ręcznie");
		linkLabelUwagiPomoc = Kontrolki.LinkPomoc(PomocUwagiPubliczne);
		textBoxNazwaBanku = Kontrolki.TextBox(podpowiedz: "Nazwa banku", szerokosc: 120);
		menuKSeFGenerujXML = Kontrolki.MenuItem("Generuj XML", GenerujXML);
		menuKSeFZapiszXML = Kontrolki.MenuItem("Zapisz XML", ZapiszXML);
		menuKSeFZapiszWizualizacje = Kontrolki.MenuItem("Zapisz PDF z wizualizacją", ZapiszWizualizacje);
		menuKSeFKopiujOdnosnik = Kontrolki.MenuItem("Kopiuj odnośnik do schowka", KopiujOdnosnik);
		menuKSeFOtworzOdnosnik = Kontrolki.MenuItem("Otwórz odnośnik w przeglądarce", OtworzOdnosnik);
		buttonDropDownKSeF = Kontrolki.ButtonMenu("e-Faktura", [menuKSeFGenerujXML, menuKSeFZapiszXML, menuKSeFZapiszWizualizacje, menuKSeFKopiujOdnosnik, menuKSeFOtworzOdnosnik]);

		buttonRachunek.Height = 23;
		buttonKurs.Width = 30;
		Dymek(buttonKurs, DymekKursu);

		kontroler.Slownik<ProceduraMarży>(comboBoxProceduraMarzy);
		kontroler.Slownik<SkutekKorekty>(comboBoxSkutekKorekty);

		kontroler.Powiazanie(textBoxNumer, faktura => faktura.Numer);
		kontroler.Powiazanie(comboBoxWaluta, faktura => faktura.WalutaRef);
		kontroler.Powiazanie(numericUpDownKurs, faktura => faktura.KursWaluty, KursZmieniony);

		kontroler.Powiazanie(comboBoxNIPSprzedawcy, faktura => faktura.NIPSprzedawcy);
		kontroler.Powiazanie(comboBoxNazwaSprzedawcy, faktura => faktura.NazwaSprzedawcy);
		kontroler.Powiazanie(textBoxDaneSprzedawcy, faktura => faktura.DaneSprzedawcy);

		kontroler.Powiazanie(comboBoxNIPNabywcy, faktura => faktura.NIPNabywcy);
		kontroler.Powiazanie(comboBoxNazwaNabywcy, faktura => faktura.NazwaNabywcy);
		kontroler.Powiazanie(textBoxDaneNabywcy, faktura => faktura.DaneNabywcy);

		kontroler.Powiazanie(dateTimePickerDataWystawienia, faktura => faktura.DataWystawienia, UstawDateWystawienia, AktualizujPodpowiedzNumeru);
		kontroler.Powiazanie(dateTimePickerDataSprzedazy, faktura => faktura.DataSprzedazy, () => { AktualizujPodpowiedzNumeru(); SprawdzAktualnoscKursu(); });
		kontroler.Powiazanie(dateTimePickerDataWprowadzenia, faktura => faktura.DataWprowadzenia);
		kontroler.Powiazanie(dateTimePickerTerminPlatnosci, faktura => faktura.TerminPlatnosci);

		kontroler.Powiazanie(comboBoxSposobPlatnosci, faktura => faktura.OpisSposobuPlatnosci);
		kontroler.Powiazanie(textBoxRachunekBankowy, faktura => faktura.RachunekBankowy);
		kontroler.Powiazanie(textBoxNazwaBanku, faktura => faktura.NazwaBanku);

		kontroler.Powiazanie(numericUpDownNetto, faktura => faktura.RazemNetto);
		kontroler.Powiazanie(numericUpDownVat, faktura => faktura.RazemVat);
		kontroler.Powiazanie(numericUpDownBrutto, faktura => faktura.RazemBrutto, wartoscZmieniona: delegate { if (numericUpDownBrutto.Enabled) PrzeliczRazem(); });

		kontroler.Powiazanie(textBoxUwagiPubliczne, faktura => faktura.UwagiPubliczne);
		kontroler.Powiazanie(textBoxUwagiWewnetrzne, faktura => faktura.UwagiWewnetrzne);

		kontroler.Powiazanie(checkBoxTP, faktura => faktura.CzyTP);
		kontroler.Powiazanie(comboBoxProcentKosztow, faktura => faktura.ProcentKosztow.ToString("0") + "%", (faktura, wartosc) => faktura.ProcentKosztow = Int32.TryParse(wartosc.TrimEnd(' ', '%'), out var liczba) ? liczba : 100);
		kontroler.Powiazanie(comboBoxProcentVat, faktura => faktura.ProcentVatNaliczonego.ToString("0") + "%", (faktura, wartosc) => faktura.ProcentVatNaliczonego = Int32.TryParse(wartosc.TrimEnd(' ', '%'), out var liczba) ? liczba : 100);
		kontroler.Powiazanie(checkBoxZakupSrodkowTrwalych, faktura => faktura.CzyZakupSrodkowTrwalych);
		kontroler.Powiazanie(checkBoxReczneKwoty, faktura => faktura.CzyWartosciReczne, UstawRazem);
		kontroler.Powiazanie(checkBoxWDT, faktura => faktura.CzyWDT);
		kontroler.Powiazanie(checkBoxWNT, faktura => faktura.CzyWNT);
		kontroler.Powiazanie(textBoxOpisZdarzenia, faktura => faktura.OpisZdarzenia);
		kontroler.Powiazanie(comboBoxProceduraMarzy, faktura => faktura.ProceduraMarzy);
		kontroler.Powiazanie(comboBoxSkutekKorekty, faktura => faktura.SkutekKorekty);

		kontroler.Powiazanie(textBoxKSeFXML, faktura => faktura.XMLKSeFFmt);
		kontroler.Powiazanie(textBoxNumerKSeF, faktura => faktura.NumerKSeF);

		Wymagane(textBoxDaneNabywcy);
		Wymagane(textBoxDaneSprzedawcy);
		Wymagane(comboBoxNazwaNabywcy);
		Wymagane(comboBoxNazwaSprzedawcy);
		Wymagane(comboBoxSposobPlatnosci);
		Wymagane(comboBoxWaluta);
		Walidacja<ProceduraMarży>(comboBoxProceduraMarzy, WalidacjaProceduryMarzy, false);
		Walidacja(textBoxNumer, WalidacjaNumer, false);

		var naglowek = new Siatka([140, 0, -1, 20, 0, 0, 0, 20, 0, 0, 0], []);
		naglowek.DodajWiersz([labelRodzaj, Kontrolki.Label("Numer"), textBoxNumer, null, Kontrolki.Label("Waluta"), comboBoxWaluta, buttonWaluta, null, Kontrolki.Label("Kurs"), numericUpDownKurs, buttonKurs]);

		var sprzedawca = new Siatka([0, -1, 0, 0], []);
		sprzedawca.DodajWiersz("NIP", [comboBoxNIPSprzedawcy, buttonSprzedawca, buttonNowySprzedawca]);
		sprzedawca.DodajWiersz("Nazwa", [(comboBoxNazwaSprzedawcy, 3)]);
		sprzedawca.DodajWiersz("Adres", [(textBoxDaneSprzedawcy, 3)]);

		var nabywca = new Siatka([0, -1, 0, 0], []);
		nabywca.DodajWiersz("NIP", [comboBoxNIPNabywcy, buttonNabywca, buttonNowyNabywca]);
		nabywca.DodajWiersz("Nazwa", [(comboBoxNazwaNabywcy, 3)]);
		nabywca.DodajWiersz("Adres", [(textBoxDaneNabywcy, 3)]);

		var kontrahenci = new Siatka([-1, -1], []);
		kontrahenci.DodajWiersz([
			new Grupa("Sprzedawca", sprzedawca),
			new Grupa("Nabywca", nabywca)
			]);

		var daty = new DwieKolumny();
		daty.DodajWiersz(dateTimePickerDataWystawienia, "Data wystawienia");
		daty.DodajWiersz(dateTimePickerDataSprzedazy, "Data sprzedaży");
		daty.DodajWiersz(dateTimePickerDataWprowadzenia, "Data wprowadzenia");

		var platnosc = new Siatka([0, -1, 0, 0], []);
		platnosc.DodajWiersz("Sposób płatności", [(comboBoxSposobPlatnosci, 2), (buttonSposobPlatnosci, 1)]);
		platnosc.DodajWiersz("Termin płatności", [(dateTimePickerTerminPlatnosci, 3)]);
		platnosc.DodajWiersz("Numer rachunku", [(textBoxRachunekBankowy, 1), (textBoxNazwaBanku, 1), (buttonRachunek, 1)]);

		var razem = new DwieKolumny();
		razem.DodajWiersz(numericUpDownNetto, "Netto");
		razem.DodajWiersz(numericUpDownVat, "VAT");
		razem.DodajWiersz(numericUpDownBrutto, "Brutto");

		var datyPlatnoscKwoty = new Siatka([0, -1, 0], []);
		datyPlatnoscKwoty.DodajWiersz([
			new Grupa("Daty", daty),
			new Grupa("Płatności", platnosc),
			new Grupa("Razem", razem)
			]);

		pozycjeFaktury = Spisy.PozycjeFaktur();
		wplaty = Spisy.Wplaty();
		pliki = Spisy.Pliki();
		dodatkowePodmioty = Spisy.DodatkowePodmioty();

#if WINFORMS
		Grupa grupaUwagiPubliczne;
		linkLabelUwagiPomoc.Anchor = AnchorStyles.Bottom;
		var uwagi = new Siatka([-1, -1], [-1]);
		uwagi.DodajWiersz([
			grupaUwagiPubliczne = new Grupa("Uwagi (drukowane na fakturze)", textBoxUwagiPubliczne),
			new Grupa("Uwagi (wewnętrzne)", textBoxUwagiWewnetrzne)
			]);

		grupaUwagiPubliczne.Controls.Add(linkLabelUwagiPomoc);
		linkLabelUwagiPomoc.Location = new Point(textBoxUwagiPubliczne.Width - 20, textBoxUwagiPubliczne.Height);
		linkLabelUwagiPomoc.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
		linkLabelUwagiPomoc.BringToFront();
#endif
#if AVALONIA
		var uwagi = new Siatka([-1, 0, -1], [-1]);
		uwagi.DodajWiersz([
			new Grupa("Uwagi (drukowane na fakturze)", textBoxUwagiPubliczne),
			linkLabelUwagiPomoc,
			new Grupa("Uwagi (wewnętrzne)", textBoxUwagiWewnetrzne)
			]);
#endif
		var podatki = new Siatka([0, 0, 20, 0, -1], []);
		podatki.DodajWiersz("Udział w kosztach", [comboBoxProcentKosztow, null, checkBoxWDT]);
		podatki.DodajWiersz("Udział w VAT naliczonym", [comboBoxProcentVat, null, checkBoxWNT]);
		podatki.DodajWiersz("Opis zdarzenia na PKPiR", [textBoxOpisZdarzenia, null, checkBoxTP]);
		podatki.DodajWiersz("Procedura marży", [comboBoxProceduraMarzy, null, checkBoxZakupSrodkowTrwalych]);
		podatki.DodajWiersz("Skutek korekty", [comboBoxSkutekKorekty, null, checkBoxReczneKwoty]);

		textBoxDataKSeF.ReadOnly = true;
		buttonDropDownKSeF.Width = 120;
		var ksef = new Siatka([0, 0, 20, 0, 0, 0, -1], [0, -1]);
		ksef.DodajWiersz("Numer KSeF", [textBoxNumerKSeF, null, Kontrolki.Label("Data KSeF"), textBoxDataKSeF, buttonDropDownKSeF]);
		ksef.DodajWiersz([(textBoxKSeFXML, 7)]);

#if AVALONIA
		pozycjeFaktury.MinHeight = 200;
#endif
		zakladki = new Zakladki();
		zakladki.Dodaj("Pozycje", pozycjeFaktury);
		zakladki.Dodaj("Wpłaty", wplaty);
		zakladki.Dodaj("Pliki", pliki);
		zakladki.Dodaj("Uwagi", uwagi);
		zakladki.Dodaj("Dodatkowe podmioty", dodatkowePodmioty);
		tabPagePodatki = zakladki.Dodaj("Podatki", podatki);
		tabPageKSeF = zakladki.Dodaj("KSeF", ksef);

		var uklad = new Siatka([-1], [0, 0, 0, -1]);
		uklad.DodajWiersz([naglowek]);
		uklad.DodajWiersz([kontrahenci]);
		uklad.DodajWiersz([datyPlatnoscKwoty]);
		uklad.DodajWiersz([zakladki]);

		pozycjeFaktury.Spis.RekordyZmienione += PrzeliczRazem;

		UstawZawartosc(uklad);
	}

	private string? WalidacjaProceduryMarzy(ProceduraMarży wartosc)
	{
		if (Rekord.Rodzaj != RodzajFaktury.VatMarża && Rekord.Rodzaj != RodzajFaktury.KorektaVatMarży) return null;
		if (wartosc == ProceduraMarży.NieDotyczy)
		{
			zakladki.SelectedTab = tabPagePodatki;
			return "Należy wybrać procedurę marży dla faktury Vat marża.";
		}
		return null;
	}

	private string? WalidacjaNumer(string? numer)
	{
		if (String.IsNullOrWhiteSpace(numer)) return Rekord.Numerator.HasValue ? null : "Należy uzupełnić numer faktury.";
		var innaFaktura = Kontekst.Baza.Faktury.FirstOrDefault(faktura => faktura.Numer == Rekord.Numer && faktura.NIPSprzedawcy == Rekord.NIPSprzedawcy && faktura.Id != Rekord.Id);
		if (innaFaktura != null) return Rekord.CzySprzedaz ? $"Faktura z takim numerem była już wystawiona {innaFaktura.DataWystawienia:d MMMM yyyy}." : $"Faktura od tego kontrahenta z takim samym numerem była wprowadzona {innaFaktura.DataWprowadzenia:d MMMM yyyy}.";
		return null;
	}

	private void PrzeliczRazem()
	{
		Rekord.PrzeliczRazem(Kontekst.Baza);
		kontroler.AktualizujKontrolki();
	}

	protected override void KontekstGotowy()
	{
		base.KontekstGotowy();

		new Slownik<Waluta>(
			Kontekst, comboBoxWaluta, buttonWaluta,
			Kontekst.Baza.Waluty.OrderBy(waluta => waluta.Nazwa).ToList,
			waluta => waluta.Skrot,
			UstawWalute,
			Spisy.Waluty)
			.Zainstaluj();

		new Slownik<SposobPlatnosci>(
			Kontekst, comboBoxSposobPlatnosci, buttonSposobPlatnosci,
			Kontekst.Baza.SposobyPlatnosci.OrderBy(sposobPlatnosci => sposobPlatnosci.Nazwa).ToList,
			sposobPlatnosci => sposobPlatnosci.Nazwa,
			sposobPlatnosci => { if (UstawSposobPlatnosci(Rekord, sposobPlatnosci)) kontroler.AktualizujKontrolki(); },
			Spisy.SposobyPlatnosci)
			.Zainstaluj();

		slownikNabywcaNIP = new Slownik<Kontrahent>(
			Kontekst, comboBoxNIPNabywcy, buttonNabywca,
			Kontekst.Baza.Kontrahenci.Where(kontrahent => !kontrahent.CzyArchiwalny && !kontrahent.CzyImportKSeF && kontrahent.CzyPodmiot == !CzySprzedaz).OrderBy(kontrahent => kontrahent.NIP).ToList,
			kontrahent => kontrahent.NIP,
			kontrahent => { if (UstawNabywce(Rekord, kontrahent)) kontroler.AktualizujKontrolki(); },
			Spisy.Kontrahenci);
		slownikNabywcaNIP.Zainstaluj();

		slownikNabywcaNazwa = new Slownik<Kontrahent>(
			Kontekst, comboBoxNazwaNabywcy, null,
			Kontekst.Baza.Kontrahenci.Where(kontrahent => !kontrahent.CzyArchiwalny && !kontrahent.CzyImportKSeF && kontrahent.CzyPodmiot == !CzySprzedaz).OrderBy(kontrahent => kontrahent.Nazwa).ToList,
			kontrahent => kontrahent.PelnaNazwaLubNazwa,
			kontrahent => { if (UstawNabywce(Rekord, kontrahent)) kontroler.AktualizujKontrolki(); },
			Spisy.Kontrahenci);
		slownikNabywcaNazwa.Zainstaluj();

		slownikSprzedawcaNazwa = new Slownik<Kontrahent>(
			Kontekst, comboBoxNIPSprzedawcy, buttonSprzedawca,
			Kontekst.Baza.Kontrahenci.Where(kontrahent => !kontrahent.CzyArchiwalny && !kontrahent.CzyImportKSeF && kontrahent.CzyPodmiot == CzySprzedaz).OrderBy(kontrahent => kontrahent.NIP).ToList,
			kontrahent => kontrahent.NIP,
			kontrahent => { if (UstawSprzedawce(Rekord, kontrahent)) kontroler.AktualizujKontrolki(); },
			Spisy.Kontrahenci);
		slownikSprzedawcaNazwa.Zainstaluj();

		slownikSprzedawcaNIP = new Slownik<Kontrahent>(
			Kontekst, comboBoxNazwaSprzedawcy, null,
			Kontekst.Baza.Kontrahenci.Where(kontrahent => !kontrahent.CzyArchiwalny && !kontrahent.CzyImportKSeF && kontrahent.CzyPodmiot == CzySprzedaz).OrderBy(kontrahent => kontrahent.Nazwa).ToList,
			kontrahent => kontrahent.PelnaNazwaLubNazwa,
			kontrahent => { if (UstawSprzedawce(Rekord, kontrahent)) kontroler.AktualizujKontrolki(); },
			Spisy.Kontrahenci);
		slownikSprzedawcaNIP.Zainstaluj();
	}

	private bool UstawNabywce(Faktura rekord, Kontrahent? kontrahent)
	{
		if (kontrahent == null || rekord.NabywcaRef == kontrahent.Ref) return false;
		rekord.UstawNabywce(kontrahent);
		if (kontrahent.SposobPlatnosciRef.IsNotNull) comboBoxSposobPlatnosci.SelectedValue = kontrahent.SposobPlatnosciRef;
		if (kontrahent.DomyslnaWalutaRef.IsNotNull) comboBoxWaluta.SelectedValue = kontrahent.DomyslnaWalutaRef;
		return true;
	}

	private bool UstawSprzedawce(Faktura rekord, Kontrahent? kontrahent)
	{
		if (kontrahent == null || rekord.SprzedawcaRef == kontrahent.Ref) return false;
		rekord.UstawSprzedawce(kontrahent);
		if (kontrahent.SposobPlatnosciRef.IsNotNull) comboBoxSposobPlatnosci.SelectedValue = kontrahent.SposobPlatnosciRef;
		UstawDostepnoscRachunkowKontrahenta();
		return true;
	}

	private void UstawDostepnoscRachunkowKontrahenta()
	{
		if (Rekord == null || Rekord.SprzedawcaRef.IsNull)
		{
			buttonRachunek.Enabled = false;
			return;
		}
		var rachunki = Kontekst.Baza.RachunkiKontrahentow.Where(rachunekKontrahenta => rachunekKontrahenta.KontrahentId == Rekord.SprzedawcaRef.Id).ToList();
		buttonRachunek.Enabled = rachunki.Count > 0;
	}

	/// <summary>
	/// Odświeża podpowiedź numeru faktury (numer, jaki zostanie nadany przy zapisie) na podstawie
	/// bieżących dat dokumentu. Dzięki temu przy numeracji według daty sprzedaży zmiana miesiąca
	/// daty sprzedaży od razu pokazuje numer z właściwym miesiącem i kolejnym numerem w tym miesiącu.
	/// </summary>
	private void AktualizujPodpowiedzNumeru()
	{
		if (Rekord == null || Kontekst == null) return;
		if (!String.IsNullOrWhiteSpace(Rekord.Numer) || !Rekord.Numerator.HasValue) return;
		try
		{
			textBoxNumer.PlaceholderText = Numerator.NadajNumer(Kontekst.Baza, Rekord.Numerator.Value, Rekord.Podstawienie, zwiekszLicznik: false);
		}
		catch (ApplicationException)
		{
			/* brak definicji numeratora lub błędny format - podpowiedź jest tylko pomocnicza */
		}
	}

	private void UstawDateWystawienia(Faktura rekord, DateTime dataWystawienia)
	{
		if (rekord.DataWystawienia == dataWystawienia) return;
		rekord.DataWystawienia = dataWystawienia;
		var sposobPlatnosci = Kontekst.Baza.ZnajdzLubNull(Rekord.SposobPlatnosciRef);
		if (sposobPlatnosci == null) return;
		Rekord.TerminPlatnosci = Rekord.DataWystawienia.AddDays(sposobPlatnosci.LiczbaDni);
		kontroler.AktualizujKontrolki();
	}

	private void UstawWalute(Waluta? waluta)
	{
		if (waluta == null) return;
		if (Rekord == null) return;
		numericUpDownKurs.Enabled = !waluta.CzyDomyslna;
		buttonKurs.Enabled = !waluta.CzyDomyslna;
		if (waluta.CzyDomyslna && Rekord.KursWaluty != 1) numericUpDownKurs.Value = 1;
	}

	private bool UstawSposobPlatnosci(Faktura rekord, SposobPlatnosci? sposobPlatnosci)
	{
		if (sposobPlatnosci == null || rekord == null || rekord.SposobPlatnosciRef == sposobPlatnosci.Ref) return false;
		rekord.UstawSposobPlatnosci(sposobPlatnosci);
		return true;
	}

	private void UstawRazem()
	{
		if (!Rekord.CzyWartosciReczne)
		{
			Rekord.PrzeliczRazem(Kontekst.Baza);
			kontroler.AktualizujKontrolki();
		}
		numericUpDownNetto.Enabled = Rekord.CzyWartosciReczne;
		numericUpDownVat.Enabled = Rekord.CzyWartosciReczne;
		numericUpDownBrutto.Enabled = Rekord.CzyWartosciReczne || Rekord.CzyZaliczka;
	}

	private void WybierzRachunek()
	{
		using var nowyKontekst = new Kontekst(Kontekst);
		using var spis = Spisy.RachunkiKontrahenta();
		spis.Spis.KontrahentRef = Rekord.SprzedawcaRef;
		spis.Spis.Kontekst = nowyKontekst;
		var wybrany = Spisy.Wybierz(nowyKontekst, spis, "Wybierz rachunek", default);
		if (wybrany == null) return;
		Rekord.RachunekBankowy = wybrany.NumerRachunku;
		Rekord.NazwaBanku = wybrany.NazwaBanku;
		kontroler.AktualizujKontrolki();
	}

	private void PobierzKurs()
	{
		OknoPostepu.Uruchom(async cancellationToken =>
		{
			var waluta = Kontekst.Baza.Znajdz(Rekord.WalutaRef);
			Rekord.KursWaluty = await IO.NBP.PobierzSredniKursWaluty(waluta, Rekord.DataSprzedazy.AddDays(-1), cancellationToken);
		});

		kontroler.AktualizujKontrolki();
		OznaczKursJakoAktualny();
	}

	/// <summary>Dzień tabeli NBP, z której powinien pochodzić kurs dla danej daty sprzedaży (art. 31a ust. 1).</summary>
	private static DateTime DzienTabeliKursu(DateTime dataSprzedazy) => DniWolneOdPracy.OstatniDzienRoboczy(dataSprzedazy.Date.AddDays(-1));

	/// <summary>
	/// Czy po zmianie daty sprzedaży faktury w walucie obcej kurs pozostał z poprzedniej daty. Zmiana daty
	/// w obrębie tej samej tabeli NBP (np. z soboty na poniedziałek) nie wymaga nowego kursu.
	/// </summary>
	private bool CzyKursNieaktualny(out Waluta? waluta)
	{
		waluta = null;
		if (Rekord == null || Kontekst == null || dataSprzedazyKursu == null) return false;
		waluta = Kontekst.Baza.ZnajdzLubNull(Rekord.WalutaRef);
		if (waluta == null || waluta.CzyDomyslna) return false;
		return DzienTabeliKursu(Rekord.DataSprzedazy) != DzienTabeliKursu(dataSprzedazyKursu.Value) || CzyWalutaZmienionaBezKursu() || CzyNowaFakturaBezKursu();
	}

	/// <summary>
	/// Kurs nie zmienił się od wczytania rekordu, a waluta została zmieniona (np. z PLN na EUR) albo faktura jest nowa
	/// (np. "Wystaw podobną" kopiuje kurs z faktury źródłowej). Porównywany jest tylko stan po wczytaniu i przy
	/// zapisie, bo słownik walut zgłasza w trakcie edycji także wartości chwilowe.
	/// </summary>
	private bool CzyWalutaZmienionaBezKursu()
		=> walutaPoczatkowa != null && Rekord.WalutaRef != walutaPoczatkowa.Value && Rekord.KursWaluty == kursPoczatkowy;

	private bool CzyNowaFakturaBezKursu()
		=> walutaPoczatkowa != null && czyNowaFaktura && Rekord.WalutaRef == walutaPoczatkowa.Value && Rekord.KursWaluty == kursPoczatkowy;

	private void SprawdzAktualnoscKursu()
	{
		if (CzyKursNieaktualny(out _)) Dymek(buttonKurs, $"{DymekKursu}\nData sprzedaży została zmieniona, a kurs waluty nie - kurs powinien pochodzić z tabeli NBP z dnia {DzienTabeliKursu(Rekord.DataSprzedazy):d}.");
		else if (dataSprzedazyKursu != null) Dymek(buttonKurs, DymekKursu);
	}

	private void OznaczKursJakoAktualny()
	{
		if (Rekord == null || dataSprzedazyKursu == null) return;
		dataSprzedazyKursu = Rekord.DataSprzedazy.Date;
		Dymek(buttonKurs, DymekKursu);
	}

	// Kurs wpisany ręcznie albo pobrany przyciskiem "NBP" uznajemy za świadomą decyzję użytkownika.
	private void KursZmieniony() => OznaczKursJakoAktualny();

	/// <summary>
	/// Przy zapisie: jeśli data sprzedaży zmieniła się bez zmiany kursu, pyta, czy pobrać kurs NBP.
	/// Kurs nigdy nie zmienia się bez potwierdzenia użytkownika.
	/// </summary>
	private void PrzypomnijOKursie()
	{
		if (!CzyKursNieaktualny(out var waluta) || waluta == null) return;
		var dataSprzedazy = Rekord.DataSprzedazy.Date;
		var dzienTabeli = DzienTabeliKursu(dataSprzedazy);
		var powod = CzyWalutaZmienionaBezKursu() ? $"Waluta faktury została zmieniona na {waluta.Skrot}, ale kurs waluty ({Rekord.KursWaluty}) pozostał bez zmian."
			: CzyNowaFakturaBezKursu() ? $"Kurs waluty {waluta.Skrot} ({Rekord.KursWaluty}) nie był aktualizowany dla tej faktury (np. został skopiowany z innej faktury)."
			: $"Data sprzedaży została zmieniona z {dataSprzedazyKursu:d} na {dataSprzedazy:d}, ale kurs waluty {waluta.Skrot} ({Rekord.KursWaluty}) pozostał bez zmian.";
		if (!OknoKomunikatu.PytanieTakNie($"{powod}\n\nPobrać kurs średni NBP z dnia {dzienTabeli:d}?")) return;
		try
		{
			var kurs = Rekord.KursWaluty;
			OknoPostepu.Uruchom(async cancellationToken => kurs = await IO.NBP.PobierzSredniKursWaluty(waluta, dataSprzedazy.AddDays(-1), cancellationToken));
			Rekord.KursWaluty = kurs;
		}
		catch (Exception exc)
		{
			OknoKomunikatu.Ostrzezenie($"Nie udało się pobrać kursu NBP: {exc.Message}\n\nFaktura zostanie zapisana z dotychczasowym kursem {Rekord.KursWaluty}.");
		}
	}

	protected override void PrzygotujRekord(Faktura rekord)
	{
		base.PrzygotujRekord(rekord);
		var czyBezWaluty = rekord.WalutaRef.IsNull;
		if (czyBezWaluty) rekord.WalutaRef = Kontekst.Baza.Waluty.FirstOrDefault(waluta => waluta.CzyDomyslna);
		if (rekord.SposobPlatnosciRef.IsNull && rekord.CzySprzedaz) UstawSposobPlatnosci(rekord, Kontekst.Baza.SposobyPlatnosci.FirstOrDefault(sposobPlatnosci => sposobPlatnosci.CzyDomyslny));
		if (rekord.SprzedawcaRef.IsNull && rekord.CzySprzedaz)
		{
			// Rachunek już obecny na rekordzie (np. skopiowany przez "Wystaw podobną") ma pierwszeństwo przed rachunkiem z karty sprzedawcy.
			var (rachunekBankowy, nazwaBanku) = (rekord.RachunekBankowy, rekord.NazwaBanku);
			UstawSprzedawce(rekord, Kontekst.Baza.Kontrahenci.FirstOrDefault(kontrahent => kontrahent.CzyPodmiot && !kontrahent.CzyArchiwalny));
			if (!String.IsNullOrWhiteSpace(rachunekBankowy)) (rekord.RachunekBankowy, rekord.NazwaBanku) = (rachunekBankowy, nazwaBanku);
		}
		// Nowa faktura sprzedaży bez ustalonej waluty: waluta zgodna z podstawionym rachunkiem sprzedawcy,
		// jeśli w słowniku rachunków sprzedawcy jest on przypisany do waluty.
		if (czyBezWaluty && rekord.CzySprzedaz && rekord.SprzedawcaRef.IsNotNull && !String.IsNullOrWhiteSpace(rekord.RachunekBankowy))
		{
			var walutaRachunku = Kontekst.Baza.RachunkiKontrahentow
				.Where(rachunekKontrahenta => rachunekKontrahenta.KontrahentId == rekord.SprzedawcaRef.Id && rachunekKontrahenta.WalutaId != null)
				.AsEnumerable()
				.FirstOrDefault(rachunekKontrahenta => TenSamRachunek(rachunekKontrahenta.NumerRachunku, rekord.RachunekBankowy))?.WalutaRef;
			if (walutaRachunku != null)
			{
				rekord.WalutaRef = walutaRachunku.Value;
				if (rekord.KursWaluty == 0) rekord.KursWaluty = 1; // jak po przełączeniu z waluty domyślnej; przy zapisie pojawi się pytanie o kurs NBP
			}
		}
		if (rekord.NabywcaRef.IsNull && rekord.CzyZakup) UstawNabywce(rekord, Kontekst.Baza.Kontrahenci.FirstOrDefault(kontrahent => kontrahent.CzyPodmiot && !kontrahent.CzyArchiwalny));
		if (rekord.CzyZakup)
		{
			var domyslnaStawkaVat = Kontekst.Baza.StawkiVat.FirstOrDefault(vat => vat.CzyDomyslna);
			if (domyslnaStawkaVat != null && domyslnaStawkaVat.Wartosc == 0 && domyslnaStawkaVat.Skrot != null && domyslnaStawkaVat.Skrot.Contains("zw", StringComparison.CurrentCultureIgnoreCase)) rekord.ProcentVatNaliczonego = 0;
		}
	}

	protected override void RekordGotowy()
	{
		base.RekordGotowy();
		UstawRazem();
		UstawDostepnoscRachunkowKontrahenta();
		dataSprzedazyKursu = Rekord.DataSprzedazy.Date;
		walutaPoczatkowa = Rekord.WalutaRef;
		kursPoczatkowy = Rekord.KursWaluty;
		// Nowy rekord jest zapisywany w transakcji jeszcze przed otwarciem edytora (DodajRekordAkcja.UtworzRekord),
		// więc o nowej fakturze świadczy brak numeru - numer nadaje dopiero ZakonczWystawianie przy zapisie.
		czyNowaFaktura = String.IsNullOrWhiteSpace(Rekord.Numer);
		wplaty.Spis.FakturaRef = Rekord;
		wplaty.Spis.Kontekst = Kontekst;
		pozycjeFaktury.Spis.FakturaRef = Rekord;
		pozycjeFaktury.Spis.Kontekst = Kontekst;
		pliki.Spis.FakturaRef = Rekord;
		pliki.Spis.Kontekst = Kontekst;
		dodatkowePodmioty.Spis.FakturaRef = Rekord;
		dodatkowePodmioty.Spis.Kontekst = Kontekst;
		menuKSeFKopiujOdnosnik.Enabled = !String.IsNullOrEmpty(Rekord.URLKSeF) || !String.IsNullOrEmpty(Rekord.XMLKSeF);
		menuKSeFOtworzOdnosnik.Enabled = !String.IsNullOrEmpty(Rekord.URLKSeF) || !String.IsNullOrEmpty(Rekord.XMLKSeF);
		menuKSeFZapiszXML.Enabled = !String.IsNullOrEmpty(Rekord.XMLKSeF) || CzySprzedaz;
		menuKSeFZapiszWizualizacje.Enabled = !String.IsNullOrEmpty(Rekord.XMLKSeF);

		var fakturaKorygowana = Kontekst.Baza.ZnajdzLubNull(Rekord.FakturaKorygowanaRef);

		if (Rekord.Rodzaj == RodzajFaktury.Sprzedaż) labelRodzaj.Text = "Sprzedaż";
		else if (Rekord.Rodzaj == RodzajFaktury.Zakup) labelRodzaj.Text = "Zakup";
		else if (Rekord.Rodzaj == RodzajFaktury.KorektaSprzedaży) labelRodzaj.Text = "Korekta sprzedaży " + fakturaKorygowana?.Numer;
		else if (Rekord.Rodzaj == RodzajFaktury.KorektaZakupu) labelRodzaj.Text = "Korekta zakupu " + fakturaKorygowana?.Numer;
		else if (Rekord.Rodzaj == RodzajFaktury.Proforma) labelRodzaj.Text = "Proforma";
		else if (Rekord.Rodzaj == RodzajFaktury.DowódWewnętrzny) labelRodzaj.Text = "Dowód wewnętrzny";
		else if (Rekord.Rodzaj == RodzajFaktury.VatMarża) labelRodzaj.Text = "Vat marża";
		else if (Rekord.Rodzaj == RodzajFaktury.KorektaVatMarży) labelRodzaj.Text = "Korekta vat marży";
		else if (Rekord.Rodzaj == RodzajFaktury.KorektaRachunku) labelRodzaj.Text = "Korekta rachunku";
		else labelRodzaj.Text = Rekord.Rodzaj.ToString();

		textBoxDataKSeF.Text = Rekord.DataKSeF == null ? "" : Rekord.DataKSeF.Value.ToString(Wyglad.FormatCzasu);

		AktualizujPodpowiedzNumeru();

		if (Rekord.CzySprzedaz)
		{
			checkBoxTP.Enabled = true;
			comboBoxProcentKosztow.Enabled = false;
			comboBoxProcentVat.Enabled = false;
			checkBoxZakupSrodkowTrwalych.Enabled = false;
			checkBoxWDT.Enabled = true;
			checkBoxWNT.Enabled = false;
			comboBoxProceduraMarzy.Enabled = Rekord.Rodzaj == RodzajFaktury.VatMarża || Rekord.Rodzaj == RodzajFaktury.KorektaVatMarży || Rekord.Rodzaj == RodzajFaktury.Proforma || Rekord.Rodzaj == RodzajFaktury.Zakup || Rekord.Rodzaj == RodzajFaktury.KorektaZakupu;
			comboBoxSkutekKorekty.Enabled = Rekord.CzyKorekta;

			comboBoxNIPSprzedawcy.Enabled = false;
			comboBoxNazwaSprzedawcy.Enabled = false;
			buttonSprzedawca.Enabled = false;
			buttonNowySprzedawca.Enabled = false;
			textBoxDaneSprzedawcy.Enabled = false;

			textBoxNumerKSeF.ReadOnly = true;
		}
		else
		{
			checkBoxTP.Enabled = false;
			comboBoxProcentKosztow.Enabled = true;
			comboBoxProcentVat.Enabled = true;
			checkBoxZakupSrodkowTrwalych.Enabled = true;
			checkBoxWDT.Enabled = false;
			checkBoxWNT.Enabled = true;
			comboBoxProceduraMarzy.Enabled = false;
			comboBoxSkutekKorekty.Enabled = Rekord.CzyKorekta;

			comboBoxNIPNabywcy.Enabled = false;
			comboBoxNazwaNabywcy.Enabled = false;
			buttonNabywca.Enabled = false;
			buttonNowyNabywca.Enabled = false;
			textBoxDaneNabywcy.Enabled = false;

			menuKSeFGenerujXML.Enabled = false;
			textBoxKSeFXML.ReadOnly = true;
		}

		if (Rekord.Rodzaj == RodzajFaktury.Rachunek || Rekord.Rodzaj == RodzajFaktury.KorektaRachunku)
		{
			zakladki.Usun(tabPageKSeF);
			zakladki.Usun(tabPagePodatki);
		}
	}

	protected override void EdytorGotowy()
	{
		base.EdytorGotowy();
		if (Rekord.CzyZakup) KontrolkaStartowa(comboBoxNazwaSprzedawcy);
		else KontrolkaStartowa(comboBoxNazwaNabywcy);
	}

	private void NowySprzedawca()
	{
		var kontrahent = new Kontrahent { Nazwa = comboBoxNazwaSprzedawcy.Text ?? "", NIP = comboBoxNIPSprzedawcy.Text ?? "", AdresRejestrowy = textBoxDaneSprzedawcy.Text ?? "" };
		if (!EdytorNowegoKontrahenta(kontrahent)) return;
		slownikSprzedawcaNazwa.Przeladuj();
		slownikSprzedawcaNIP.Przeladuj();
		UstawSprzedawce(Rekord, kontrahent);
		kontroler.AktualizujKontrolki();
	}

	private void NowyNabywca()
	{
		var kontrahent = new Kontrahent { Nazwa = comboBoxNazwaNabywcy.Text ?? "", NIP = comboBoxNIPNabywcy.Text ?? "", AdresRejestrowy = textBoxDaneNabywcy.Text ?? "" };
		if (!EdytorNowegoKontrahenta(kontrahent)) return;
		slownikNabywcaNazwa.Przeladuj();
		slownikNabywcaNIP.Przeladuj();
		UstawNabywce(Rekord, kontrahent);
		kontroler.AktualizujKontrolki();
	}

	private bool EdytorNowegoKontrahenta(Kontrahent kontrahent)
	{
		using var nowyKontekst = new Kontekst(Kontekst);
		using var transakcja = nowyKontekst.Transakcja();
		nowyKontekst.Dodaj(kontrahent);
		nowyKontekst.Baza.Zapisz(kontrahent);
		using var edytor = new KontrahentEdytor();
		edytor.Przygotuj(nowyKontekst, kontrahent);
		if (!DialogEdycji.Pokaz("Nowy kontrahent", edytor, nowyKontekst)) return false;
		edytor.KoniecEdycji();
		nowyKontekst.Baza.Zapisz(kontrahent);
		transakcja.Zatwierdz();
		return true;
	}

	private void GenerujXML()
	{
		if (String.IsNullOrEmpty(Rekord.Numer))
		{
			OknoKomunikatu.Ostrzezenie("Przed wygenerowaniem postaci ustrukturyzowanej należy zapisać fakturę w celu nadania jej numeru.");
			return;
		}
		if (!String.IsNullOrWhiteSpace(Rekord.XMLKSeF) && !OknoKomunikatu.PytanieTakNie("Faktura ma już wygenerowaną postać ustrukturyzowaną. Czy na pewno chcesz ją wygenerować ponownie?", domyslnie: false)) return;
		Kontekst.Baza.Zapisz(Rekord);
		var xml = IO.FA_3.Generator.ZbudujXML(Kontekst.Baza, Rekord);
		Rekord.XMLKSeF = xml;
		kontroler.AktualizujKontrolki();
	}

	private void ZapiszXML()
	{
		var nowyKontekst = new Kontekst(Kontekst);
		var akcja = new ZapiszJakoXMLLokalneAkcja();
		IEnumerable<Faktura> rekord = [ Rekord ];
		akcja.Uruchom(nowyKontekst, ref rekord);
	}

	private void ZapiszWizualizacje()
	{
		var plik = OknoWyboruPliku.Zapisz("Zapisywanie wizualizacji faktury", "Dokument PDF", "*.pdf", Rekord.NumerKSeFJakoNazwaPliku + ".pdf");
		if (plik == null) return;
		byte[] pdf = [];
		OknoPostepu.Uruchom(cancellationToken =>
		{
			pdf = IO.KSEFPDF.Generator.ZbudujPDF(Rekord.XMLKSeF, Rekord.NumerKSeF, Rekord.URLKSeF, cancellationToken);
			return Task.CompletedTask;
		});
		File.WriteAllBytes(plik, pdf);
		Process.Start(new ProcessStartInfo { UseShellExecute = true, FileName = plik });
	}

	private void KopiujOdnosnik()
	{
		var url = Rekord.URLKSeF;
		if (String.IsNullOrEmpty(url))
		{
			var podmiot = Kontekst.Baza.Kontrahenci.First(kontrahent => kontrahent.CzyPodmiot);
			using var api = new IO.KSEF2.API(podmiot.SrodowiskoKSeF);
			url = api.ZbudujUrl(Rekord.XMLKSeF, Rekord.NIPSprzedawcy, Rekord.DataWystawienia);
		}
#if AVALONIA
		Avalonia.Input.Platform.ClipboardExtensions.SetTextAsync(Kontekst.Dialog?.Clipboard!, url);
#endif
#if WINFORMS
		Clipboard.SetText(url);
#endif
	}

	private void OtworzOdnosnik()
	{
		var url = Rekord.URLKSeF;
		if (String.IsNullOrEmpty(url))
		{
			var podmiot = Kontekst.Baza.Kontrahenci.First(kontrahent => kontrahent.CzyPodmiot);
			using var api = new IO.KSEF2.API(podmiot.SrodowiskoKSeF);
			url = api.ZbudujUrl(Rekord.XMLKSeF, Rekord.NIPSprzedawcy, Rekord.DataWystawienia);
		}
		Process.Start(new ProcessStartInfo { UseShellExecute = true, FileName = url });
	}

	private const string PomocUwagiPubliczne = @"Następujące frazy zostaną rozpoznane i automatycznie umieszczone w odpowiednich polach w momencie wysyłki do KSeF:

BDO: XXXXXXXXX
KRS: XXXXXXXXXX
REGON: XXXXXXXXX
Zamówienie: XXXX lub Numer zamówienia: XXXX
Data zamówienia: XXXX-XX-XX
Przyczyna korekty: XXXX
Mechanizm podzielonej płatności lub Split payment

Pozostałe elementy tekstowe zostaną przekazane jako dodatkowy opis.";

	/// <summary>
	/// Przy zapisie faktury sprzedaży - nowej albo ze zmienioną walutą - jeśli na fakturze jest rachunek sprzedawcy
	/// innej waluty (albo nie ma rachunku), pyta, czy podstawić rachunek sprzedawcy dla waluty faktury. Ponowny zapis
	/// istniejącej faktury bez zmiany waluty o nic nie pyta. Znane rachunki to rachunki
	/// ze słownika rachunków sprzedawcy (z przypisaną walutą) oraz rachunek z karty sprzedawcy, traktowany jako
	/// rachunek waluty domyślnej. Rachunek nowej waluty (np. wybrany przyciskiem), rachunek spoza tych źródeł
	/// i rachunek ze słownika bez przypisanej waluty nie są ruszane. Bez potwierdzenia nic się nie zmienia.
	/// </summary>
	private void PrzypomnijORachunku()
	{
		if (walutaPoczatkowa == null || !Rekord.CzySprzedaz || Rekord.SprzedawcaRef.IsNull) return;
		if (!czyNowaFaktura && Rekord.WalutaRef == walutaPoczatkowa.Value) return;
		var waluta = Kontekst.Baza.ZnajdzLubNull(Rekord.WalutaRef);
		var sprzedawca = Kontekst.Baza.ZnajdzLubNull(Rekord.SprzedawcaRef);
		if (waluta == null || sprzedawca == null) return;
		var walutaDomyslna = Kontekst.Baza.Waluty.FirstOrDefault(w => w.CzyDomyslna);

		// (numer, nazwa banku, waluta) - najpierw słownik, potem rachunek z karty sprzedawcy jako rachunek waluty domyślnej
		var znane = Kontekst.Baza.RachunkiKontrahentow
			.Where(rachunekKontrahenta => rachunekKontrahenta.KontrahentId == sprzedawca.Id)
			.AsEnumerable()
			.Select(rachunekKontrahenta => (Numer: rachunekKontrahenta.NumerRachunku, Bank: rachunekKontrahenta.NazwaBanku, WalutaId: rachunekKontrahenta.WalutaId))
			.ToList();
		if (!String.IsNullOrWhiteSpace(sprzedawca.RachunekBankowy) && walutaDomyslna != null && !znane.Any(znany => TenSamRachunek(znany.Numer, sprzedawca.RachunekBankowy)))
			znane.Add((sprzedawca.RachunekBankowy, sprzedawca.NazwaBanku, walutaDomyslna.Id));

		var rachunkiWaluty = znane.Where(znany => znany.WalutaId == waluta.Id).ToList();
		if (rachunkiWaluty.Count == 0) return;
		if (rachunkiWaluty.Any(znany => TenSamRachunek(znany.Numer, Rekord.RachunekBankowy))) return;

		var czyPusty = String.IsNullOrWhiteSpace(Rekord.RachunekBankowy);
		if (!czyPusty)
		{
			var biezacy = znane.FirstOrDefault(znany => TenSamRachunek(znany.Numer, Rekord.RachunekBankowy));
			if (biezacy.Numer == null || biezacy.WalutaId == null) return; // spoza słownika i karty albo bez waluty
		}

		var proponowany = rachunkiWaluty[0];
		var opisBiezacego = czyPusty ? "nie ma numeru rachunku" : $"jest rachunek {Rekord.RachunekBankowy} przypisany do innej waluty";
		var inne = rachunkiWaluty.Count > 1 ? "\n\nSprzedawca ma więcej niż jeden rachunek w tej walucie - inny możesz wybrać przyciskiem obok numeru rachunku." : "";
		if (!OknoKomunikatu.PytanieTakNie($"Faktura jest w walucie {waluta.Skrot}, a na fakturze {opisBiezacego}.\n\nPodstawić rachunek {proponowany.Numer} ({proponowany.Bank}) przypisany do waluty {waluta.Skrot}?{inne}")) return;
		Rekord.RachunekBankowy = proponowany.Numer;
		Rekord.NazwaBanku = proponowany.Bank;
	}

	private static bool TenSamRachunek(string? a, string? b)
	{
		var na = NormalizujRachunek(a);
		return na.Length > 0 && na == NormalizujRachunek(b);
	}

	// Tylko litery i cyfry, wielkie litery; polski numer z prefiksem "PL" porównywany bez prefiksu.
	private static string NormalizujRachunek(string? numer)
	{
		var znaki = new string((numer ?? "").Where(Char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
		return znaki.Length == 28 && znaki.StartsWith("PL") && znaki.Skip(2).All(Char.IsDigit) ? znaki[2..] : znaki;
	}

	public override void KoniecEdycji()
	{
		PrzypomnijOKursie();
		PrzypomnijORachunku();
		Rekord.PoprawNumeracjePozycji(Kontekst.Baza);
		base.KoniecEdycji();
	}
}
