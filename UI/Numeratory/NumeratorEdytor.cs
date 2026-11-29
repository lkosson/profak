using ProFak.DB;

namespace ProFak.UI;

class NumeratorEdytor : Edytor<Numerator>
{
	private readonly TTextBox textBoxPrzyklad;
	private readonly SpisZAkcjami<StanNumeratora, StanNumeratoraSpis> stanyNumeratora;

	public NumeratorEdytor()
	{
		var comboBoxPrzeznaczenie = Kontrolki.DropDownList();
		var comboBoxFormat = Kontrolki.SuggestBox(["F/[Numer]", "F/[Numer:000000]", "F/[Numer:0000]/[Rok]", "F/[Numer:0000]/[Miesiac:00]/[Rok]", "F/[Numer]/[Data:yy/MM]", "F/[Numer:0000]/[Data:yyMMdd]"]);
		var textBoxGrupa = Kontrolki.TextBox();
		var linkLabelGrupa = Kontrolki.LinkPomoc(PomocFormatGrupy);
		textBoxPrzyklad = Kontrolki.TextBox();
		stanyNumeratora = Spisy.StanyNumeratorow();

		textBoxPrzyklad.ReadOnly = true;

		kontroler.Slownik<PrzeznaczenieNumeratora>(comboBoxPrzeznaczenie);

		kontroler.Powiazanie(comboBoxPrzeznaczenie, numerator => numerator.Przeznaczenie);
		kontroler.Powiazanie(comboBoxFormat, numerator => numerator.Format, delegate { textBoxGrupa.PlaceholderText = comboBoxFormat.Text; PrzeliczPrzyklad(); });
		kontroler.Powiazanie(textBoxGrupa, numerator => numerator.Grupa!, PrzeliczPrzyklad);

		Wymagane(comboBoxPrzeznaczenie);
		Wymagane(comboBoxFormat);

		var siatka = new Siatka([0, -1, 0], [0, 0, 0, 0, -1]);
		siatka.DodajWiersz("Przeznaczenie", [(comboBoxPrzeznaczenie, 2)]);
		siatka.DodajWiersz("Format", [(comboBoxFormat, 2)]);
		siatka.DodajWiersz("Grupa", [textBoxGrupa, linkLabelGrupa]);
		siatka.DodajWiersz("Przykładowy numer", [(textBoxPrzyklad, 2)]);
		siatka.DodajWiersz([(stanyNumeratora, 3)]);

		UstawZawartosc(siatka);
	}

	protected override void RekordGotowy()
	{
		base.RekordGotowy();
		stanyNumeratora.Spis.NumeratorRef = Rekord;
		stanyNumeratora.Spis.Kontekst = Kontekst;
	}

	public override void KoniecEdycji()
	{
		base.KoniecEdycji();
		ZaproponujNadgonienieNumeracji();
	}

	/// <summary>
	/// Jednorazowe sprawdzenie przy zapisie numeratora: jeśli następny numer wynikający z konfiguracji
	/// (dla dokumentu z dzisiejszą datą, jak w polu "Przykładowy numer") jest już użyty - np. przez faktury
	/// zaimportowane z KSeF albo wprowadzone ręcznie - proponuje ustawienie licznika na najwyższy zajęty numer.
	/// Kolejne numery są generowane tą samą logiką co przy nadawaniu numeru (GenerujGrupe / GenerujNumer).
	/// </summary>
	private void ZaproponujNadgonienieNumeracji()
	{
		// Rodzaje dokumentów numerowanych tym numeratorem - według istniejącego mapowania Faktura.Numerator.
		// Przeznaczenia bez odpowiadających im faktur są pomijane.
		var rodzaje = Enum.GetValues<RodzajFaktury>().Where(rodzaj => new Faktura { Rodzaj = rodzaj }.Numerator == Rekord.Przeznaczenie).ToList();
		if (rodzaje.Count == 0) return;

		var dzis = DateTime.Now.Date;
		var faktura = new Faktura { DataWystawienia = dzis, DataSprzedazy = dzis };
		string parametry, nastepnyNumer;
		StanNumeratora? stan;
		try
		{
			parametry = Rekord.GenerujGrupe(faktura.Podstawienie);
			var grupa = parametry;
			stan = Rekord.Id == 0 ? null : Kontekst.Baza.StanyNumeratorow.FirstOrDefault(stanNumeratora => stanNumeratora.NumeratorId == Rekord.Id && stanNumeratora.Parametry == grupa);
			nastepnyNumer = Rekord.GenerujNumer(faktura.Podstawienie, (stan?.OstatniaWartosc ?? 0) + 1);
		}
		catch (ApplicationException)
		{
			return; // format z nieznanym wyrażeniem - błąd widać już w polu "Przykładowy numer"
		}

		var uzyteNumery = Kontekst.Baza.Faktury.Where(dokument => rodzaje.Contains(dokument.Rodzaj)).Select(dokument => dokument.Numer).ToHashSet();
		if (!uzyteNumery.Contains(nastepnyNumer)) return;

		// Przesuwamy licznik, dopóki kolejny numer jest zajęty (pętla ograniczona liczbą użytych numerów).
		var najwyzszyZajety = (stan?.OstatniaWartosc ?? 0) + 1;
		var nowyNastepnyNumer = Rekord.GenerujNumer(faktura.Podstawienie, najwyzszyZajety + 1);
		for (var krok = 0; krok < uzyteNumery.Count && uzyteNumery.Contains(nowyNastepnyNumer); krok++)
		{
			najwyzszyZajety++;
			nowyNastepnyNumer = Rekord.GenerujNumer(faktura.Podstawienie, najwyzszyZajety + 1);
		}

		if (!OknoKomunikatu.PytanieTakNie($"Następny numer według tego numeratora to {nastepnyNumer}, ale dokument o tym numerze już istnieje (najwyższy zajęty numer: {Rekord.GenerujNumer(faktura.Podstawienie, najwyzszyZajety)}).\n\nUstawić ostatnią wartość licznika na {najwyzszyZajety}, tak aby kolejnym numerem był {nowyNastepnyNumer}?")) return;

		if (Rekord.Id == 0) Kontekst.Baza.Zapisz(Rekord);
		stan ??= new StanNumeratora { NumeratorRef = Rekord, Parametry = parametry };
		stan.OstatniaWartosc = najwyzszyZajety;
		Kontekst.Baza.Zapisz(stan);
	}

	private void PrzeliczPrzyklad()
	{
		var faktura = new Faktura { DataWystawienia = DateTime.Now.Date };
		try
		{
			textBoxPrzyklad.Text = Rekord.NadajNumer(Kontekst.Baza, faktura.Podstawienie, zwiekszLicznik: false);
		}
		catch (ApplicationException ae)
		{
			textBoxPrzyklad.Text = ae.Message;
		}
	}

	private const string PomocFormatGrupy = @"Zaawansowany parametr określający kiedy numeracja ma ponownie zaczynać się od 1.

Pozostaw to pole puste, by numeracja była restartowana według roku, miesiąca lub dnia zgodnie z wybranym formatem numeru.

Jeśli chcesz, by numeracja była resetowana rocznie, ale w numerze faktury występował także numer miesiąca, wprowadź tu wyrażenie zawierające [Rok], ale nie [Miesiac].

Elementy daty odnoszą się do daty wystawienia faktury. Aby odnieść się do daty sprzedaży, użyj prefiksu ""sprzedaz"", np. [Sprzedaz-Miesiac].";
}
