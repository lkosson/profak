using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace ProFak.DB;

public class Faktura : Rekord<Faktura>
{
	public string Numer { get; set; } = "";
	public DateTime DataWystawienia { get; set; } = DateTime.Now.Date;
	public DateTime DataSprzedazy { get; set; } = DateTime.Now.Date;
	public DateTime DataWprowadzenia { get; set; } = DateTime.Now.Date;
	public DateTime TerminPlatnosci { get; set; } = DateTime.Now.Date;
	public DateTime? DataWyslania { get; set; }
	public DateTime? DataUsuniecia { get; set; }
	public string NIPSprzedawcy { get; set; } = "";
	public string NazwaSprzedawcy { get; set; } = "";
	public string DaneSprzedawcy { get; set; } = "";
	public string NIPNabywcy { get; set; } = "";

	public string NazwaNabywcy { get; set; } = "";
	public string DaneNabywcy { get; set; } = "";
	public string RachunekBankowy { get; set; } = "";
	public string NazwaBanku { get; set; } = "";
	public string UwagiPubliczne { get; set; } = "";
	public string UwagiWewnetrzne { get; set; } = "";
	public decimal RazemNetto { get; set; }
	public decimal RazemVat { get; set; }
	public decimal RazemBrutto { get; set; }
	public decimal KursWaluty { get; set; }
	public decimal KwotaZaliczkiPrzedKorekta { get; set; }
	public string OpisSposobuPlatnosci { get; set; } = "";
	public RodzajFaktury Rodzaj { get; set; } = RodzajFaktury.Sprzedaż;
	public bool CzyWartosciReczne { get; set; }

	public decimal ProcentVatNaliczonego { get; set; }
	public decimal ProcentKosztow { get; set; }
	public bool CzyTP { get; set; }
	public bool CzyZakupSrodkowTrwalych { get; set; }
	public bool CzyWDT { get; set; }
	public bool CzyWNT { get; set; }
	public ProceduraMarży ProceduraMarzy { get; set; }
	public SkutekKorekty SkutekKorekty { get; set; }
	public string OpisZdarzenia { get; set; } = "";

	public string NumerKSeF { get; set; } = "";
	public string XMLKSeF { get; set; } = "";
	public string URLKSeF { get; set; } = "";
	public DateTime? DataKSeF { get; set; }

	public int? SprzedawcaId { get; set; }
	public int? NabywcaId { get; set; }
	public int? FakturaKorygowanaId { get; set; }
	public int? FakturaKorygujacaId { get; set; }
	public int? FakturaPierwotnaId { get; set; }
	public int? FakturaRozliczeniowaId { get; set; }
	public int? WalutaId { get; set; }
	public int? SposobPlatnosciId { get; set; }
	public int? DeklaracjaVatId { get; set; }
	public int? ZaliczkaPitId { get; set; }

	public Ref<Kontrahent> SprzedawcaRef { get => SprzedawcaId; set => SprzedawcaId = value; }
	public Ref<Kontrahent> NabywcaRef { get => NabywcaId; set => NabywcaId = value; }
	public Ref<Faktura> FakturaKorygowanaRef { get => FakturaKorygowanaId; set => FakturaKorygowanaId = value; }
	public Ref<Faktura> FakturaKorygujacaRef { get => FakturaKorygujacaId; set => FakturaKorygujacaId = value; }
	public Ref<Faktura> FakturaPierwotnaRef { get => FakturaPierwotnaId; set => FakturaPierwotnaId = value; }
	public Ref<Faktura> FakturaRozliczeniowaRef { get => FakturaRozliczeniowaId; set => FakturaRozliczeniowaId = value; }
	public Ref<Waluta> WalutaRef { get => WalutaId; set => WalutaId = value; }
	public Ref<SposobPlatnosci> SposobPlatnosciRef { get => SposobPlatnosciId; set => SposobPlatnosciId = value; }
	public Ref<DeklaracjaVat> DeklaracjaVatRef { get => DeklaracjaVatId; set => DeklaracjaVatId = value; }
	public Ref<ZaliczkaPit> ZaliczkaPitRef { get => ZaliczkaPitId; set => ZaliczkaPitId = value; }

	public Kontrahent? Sprzedawca { get; set; }
	public Kontrahent? Nabywca { get; set; }
	public Faktura? FakturaKorygowana { get; set; }
	public Faktura? FakturaKorygujaca { get; set; }
	public Faktura? FakturaPierwotna { get; set; }
	public Faktura? FakturaRozliczeniowa { get; set; }
	public Waluta? Waluta { get; set; }
	public SposobPlatnosci? SposobPlatnosci { get; set; }
	public DeklaracjaVat? DeklaracjaVat { get; set; }
	public ZaliczkaPit? ZaliczkaPit { get; set; }

	public List<PozycjaFaktury> Pozycje { get; set; } = default!;
	public List<Wplata> Wplaty { get; set; } = default!;
	public List<Plik> Pliki { get; set; } = default!;
	public List<DodatkowyPodmiot> DodatkowePodmioty { get; set; } = default!;
	public List<Faktura> Zaliczki { get; set; } = default!;

	public decimal SumaWplat => Wplaty?.Where(wplata => !CzyRozliczenie || !wplata.CzyRozliczenie).Sum(wplata => wplata.Kwota) ?? 0;
	public decimal PozostaloDoZaplaty => Math.Max(RazemBrutto - SumaWplat, 0);
	public DateTime? DataWplaty => Wplaty == null || Wplaty.Count == 0 ? null : Wplaty.Max(wplata => wplata.Data);
	public bool CzyZaplacona => PozostaloDoZaplaty == 0;
	public bool CzyKSeF => !String.IsNullOrEmpty(NumerKSeF) || DataKSeF.HasValue;
	public bool CzyPliki => Pliki?.Count() > 0;
	public int? DniPoTerminie => CzyZaplacona || DateTime.Now.Date < TerminPlatnosci.Date ? null : (int)((DateTime.Now.Date - TerminPlatnosci.Date).TotalDays);

	public decimal VatNaliczony => (RazemVat * ProcentVatNaliczonego / 100m).Zaokragl();
	public decimal VatJakoKoszty => ((RazemVat - VatNaliczony) * ProcentKosztow / 100m).Zaokragl();
	public decimal NettoJakoKoszty => (RazemNetto * ProcentKosztow / 100m).Zaokragl();
	public decimal Koszty => VatJakoKoszty + NettoJakoKoszty;

	public string RodzajFmt => Format(Rodzaj);
	public string NumerPowiazanej => FakturaKorygowana?.Numer ?? FakturaKorygujaca?.Numer ?? "";
	public string NumerPrzedUsunieciem => Numer?.Replace(" (USUNIĘTA)", "") ?? "";
	public string NumerKSeFJakoNazwaPliku => String.IsNullOrEmpty(NumerKSeF)? Numer.Replace('/', '-').Replace('\\', '-') : NumerKSeF;

	public string WalutaFmt => Waluta?.Skrot ?? "";
	public PrzeznaczenieNumeratora? Numerator => Rodzaj switch
	{
		RodzajFaktury.Sprzedaż => PrzeznaczenieNumeratora.Faktura,
		RodzajFaktury.Proforma => PrzeznaczenieNumeratora.Proforma,
		RodzajFaktury.KorektaSprzedaży => PrzeznaczenieNumeratora.KorektaSprzedaży,
		RodzajFaktury.DowódWewnętrzny => PrzeznaczenieNumeratora.DowódWewnętrzny,
		RodzajFaktury.VatMarża => PrzeznaczenieNumeratora.VatMarża,
		RodzajFaktury.KorektaVatMarży => PrzeznaczenieNumeratora.KorektaVatMarży,
		RodzajFaktury.Rachunek => PrzeznaczenieNumeratora.Rachunek,
		RodzajFaktury.KorektaRachunku => PrzeznaczenieNumeratora.KorektaRachunku,
		RodzajFaktury.Zaliczka => PrzeznaczenieNumeratora.Zaliczka,
		RodzajFaktury.KorektaZaliczki=> PrzeznaczenieNumeratora.KorektaZaliczki,
		RodzajFaktury.Rozliczenie => PrzeznaczenieNumeratora.Faktura,
		RodzajFaktury.KorektaRozliczenia => PrzeznaczenieNumeratora.KorektaSprzedaży,
		_ => null
	};

	public bool CzySprzedaz
		=> Rodzaj == RodzajFaktury.Sprzedaż
		|| Rodzaj == RodzajFaktury.KorektaSprzedaży
		|| Rodzaj == RodzajFaktury.Proforma
		|| Rodzaj == RodzajFaktury.VatMarża
		|| Rodzaj == RodzajFaktury.KorektaVatMarży
		|| Rodzaj == RodzajFaktury.Rachunek
		|| Rodzaj == RodzajFaktury.KorektaRachunku
		|| Rodzaj == RodzajFaktury.Zaliczka
		|| Rodzaj == RodzajFaktury.KorektaZaliczki
		|| Rodzaj == RodzajFaktury.Rozliczenie
		|| Rodzaj == RodzajFaktury.KorektaRozliczenia;

	public bool CzyZakup => !CzySprzedaz;
	public bool CzyZaliczka => Rodzaj is RodzajFaktury.Zaliczka or RodzajFaktury.KorektaZaliczki;
	public bool CzyRozliczenie => Rodzaj is RodzajFaktury.Rozliczenie or RodzajFaktury.KorektaRozliczenia;
	public bool CzyKorekta => Rodzaj is RodzajFaktury.KorektaSprzedaży
		or RodzajFaktury.KorektaZakupu
		or RodzajFaktury.KorektaVatMarży
		or RodzajFaktury.KorektaRachunku
		or RodzajFaktury.KorektaZaliczki
		or RodzajFaktury.KorektaRozliczenia;

	public bool CzyMechanizmPodzielonejPlatnosci => (OpisSposobuPlatnosci ?? "").Contains("podzielon", StringComparison.CurrentCultureIgnoreCase)
		|| (UwagiPubliczne ?? "").Contains("mechanizm podzielonej płatności", StringComparison.CurrentCultureIgnoreCase)
		|| (UwagiPubliczne ?? "").Contains("split payment", StringComparison.CurrentCultureIgnoreCase);

	public decimal? RazemRabat => Pozycje == null || !Pozycje.Any(p => p.RabatRazem != 0) ? null : -Pozycje.Sum(p => p.RabatRazem);
	public string PozycjeFmt => Pozycje == null ? "" : String.Join("  \n", Pozycje.Select(p => p.Opis));

	public string NazwaSkroconaSprzedawcy => Sprzedawca == null ? "" : Sprzedawca.Nazwa;
	public string NazwaSkroconaNabywcy => Nabywca == null ? "" : Nabywca.Nazwa;

	public IComparable NumerSegmenty => String.Join('/', Numer.Split('/', '-').Where(fragment => !String.IsNullOrWhiteSpace(fragment)).Select(fragment => Regex.IsMatch(fragment, @"\d+") ? fragment.PadLeft(20, '0') : fragment.PadRight(20, ' ')));

	public DateTime DataKursuNBP => DniWolneOdPracy.OstatniDzienRoboczy(DataSprzedazy.Date.AddDays(-1));

	public string XMLKSeFFmt
	{
		get
		{
			if (CzySprzedaz) return XMLKSeF;
			if (String.IsNullOrEmpty(XMLKSeF)) return "";
			try
			{
				return XDocument.Parse(XMLKSeF).ToString();
			}
			catch
			{
			}
			return XMLKSeF;
		}

		set
		{
			if (!CzySprzedaz) return;
			XMLKSeF = value;
		}
	}

	public void ZakonczWystawianie(Baza baza)
	{
		NadajNumer(baza);
		DodajWplateJesliTrzeba(baza);
	}

	public void NadajNumer(Baza baza)
	{
		if (Numerator == null) return;
		Numer = DB.Numerator.NadajNumer(baza, Numerator.Value, Podstawienie);
	}

	public void DodajWplateJesliTrzeba(Baza baza)
	{
		if (SposobPlatnosciRef.IsNull) return;
		var sposobPlatnosci = baza.Znajdz(SposobPlatnosciRef);
		if (!sposobPlatnosci.CzyZaplacone) return;
		var wplaty = baza.Wplaty.Where(e => e.FakturaId == Id).Sum(e => e.Kwota);
		if (wplaty > 0) return;
		var wplata = new Wplata { Data = DataWystawienia, Kwota = RazemBrutto, FakturaRef = this };
		baza.Zapisz(wplata);
	}

	public void PrzeliczRazem(Baza baza)
	{
		if (CzyWartosciReczne) return;
		var pozycje = baza.PozycjeFaktur.Where(pozycja => pozycja.FakturaId == Id).ToList();

		if (CzyZaliczka)
		{
			var sumaNetto = pozycje.Where(pozycja => !pozycja.CzyPrzedKorekta).Sum(pozycja => pozycja.WartoscNetto);
			var sumaBrutto = pozycje.Where(pozycja => !pozycja.CzyPrzedKorekta).Sum(pozycja => pozycja.WartoscBrutto);
			var ulamekCalosci = sumaBrutto == 0 ? 0 : RazemBrutto / sumaBrutto;
			RazemNetto = (sumaNetto * ulamekCalosci).Zaokragl();
			RazemVat = RazemBrutto - RazemNetto;
		}
		else 
		{
			RazemNetto = pozycje.Sum(pozycja => pozycja.WartoscNetto);
			RazemVat = pozycje.Sum(pozycja => pozycja.WartoscVat);
			RazemBrutto = pozycje.Sum(pozycja => pozycja.WartoscBrutto);

			if (CzyRozliczenie)
			{
				var zaliczki = baza.Faktury.Where(faktura => faktura.FakturaRozliczeniowaId == Id && (faktura.Rodzaj == RodzajFaktury.Zaliczka || faktura.Rodzaj == RodzajFaktury.KorektaZaliczki)).ToList();
				foreach (var zaliczka in zaliczki)
				{
					RazemNetto -= zaliczka.RazemNetto;
					RazemVat -= zaliczka.RazemVat;
					RazemBrutto -= zaliczka.RazemBrutto;
				}
			}
		}
	}

	public void PoprawNumeracjePozycji(Baza baza)
	{
		if (Rodzaj == RodzajFaktury.KorektaZakupu || Rodzaj == RodzajFaktury.KorektaSprzedaży || Rodzaj == RodzajFaktury.KorektaVatMarży) return;
		var pozycje = baza.PozycjeFaktur.Where(pozycja => pozycja.FakturaId == Id && !pozycja.CzyPrzedKorekta).OrderBy(pozycja => pozycja.LP).ToList();
		var lp = 1;
		foreach (var pozycja in pozycje)
		{
			if (pozycja.LP != lp)
			{
				pozycja.LP = lp;
				baza.Zapisz(pozycja);
			}
			lp++;
		}
	}

	internal IFormattable? Podstawienie(string pole)
	{
		if (String.Equals(pole, "dzien", StringComparison.CurrentCultureIgnoreCase)) return DataWystawienia.Day;
		if (String.Equals(pole, "dzień", StringComparison.CurrentCultureIgnoreCase)) return DataWystawienia.Day;
		if (String.Equals(pole, "miesiac", StringComparison.CurrentCultureIgnoreCase)) return DataWystawienia.Month;
		if (String.Equals(pole, "miesiąc", StringComparison.CurrentCultureIgnoreCase)) return DataWystawienia.Month;
		if (String.Equals(pole, "rok", StringComparison.CurrentCultureIgnoreCase)) return DataWystawienia.Year;
		if (String.Equals(pole, "data", StringComparison.CurrentCultureIgnoreCase)) return DataWystawienia;
		if (String.Equals(pole, "sprzedaz-dzien", StringComparison.CurrentCultureIgnoreCase)) return DataSprzedazy.Day;
		if (String.Equals(pole, "sprzedaz-dzień", StringComparison.CurrentCultureIgnoreCase)) return DataSprzedazy.Day;
		if (String.Equals(pole, "sprzedaz-miesiac", StringComparison.CurrentCultureIgnoreCase)) return DataSprzedazy.Month;
		if (String.Equals(pole, "sprzedaz-miesiąc", StringComparison.CurrentCultureIgnoreCase)) return DataSprzedazy.Month;
		if (String.Equals(pole, "sprzedaz-rok", StringComparison.CurrentCultureIgnoreCase)) return DataSprzedazy.Year;
		if (String.Equals(pole, "sprzedaz-data", StringComparison.CurrentCultureIgnoreCase)) return DataSprzedazy;
		return null;
	}

	public override bool CzyPasuje(string fraza)
		=> base.CzyPasuje(fraza)
		|| CzyPasuje(Numer, fraza)
		|| CzyPasuje(DataWystawienia, fraza)
		|| CzyPasuje(DataSprzedazy, fraza)
		|| CzyPasuje(DataWprowadzenia, fraza)
		|| CzyPasuje(TerminPlatnosci, fraza)
		|| CzyPasuje(NIPSprzedawcy, fraza)
		|| CzyPasuje(NazwaSprzedawcy, fraza)
		|| CzyPasuje(DaneSprzedawcy, fraza)
		|| CzyPasuje(NIPNabywcy, fraza)
		|| CzyPasuje(NazwaNabywcy, fraza)
		|| CzyPasuje(DaneNabywcy, fraza)
		|| CzyPasuje(RachunekBankowy, fraza)
		|| CzyPasuje(NazwaBanku, fraza)
		|| CzyPasuje(UwagiPubliczne, fraza)
		|| CzyPasuje(UwagiWewnetrzne, fraza)
		|| CzyPasuje(PozycjeFmt, fraza)
		|| CzyPasuje(RazemNetto, fraza)
		|| CzyPasuje(RazemVat, fraza)
		|| CzyPasuje(RazemBrutto, fraza)
		|| CzyPasuje(KursWaluty, fraza)
		|| CzyPasuje(OpisSposobuPlatnosci, fraza)
		|| CzyPasuje(RodzajFmt, fraza)
		|| CzyPasuje(CzyWartosciReczne ? "Ręczne" : "", fraza)
		|| CzyPasuje(CzyTP ? "TP" : "", fraza)
		|| CzyPasuje(CzyWDT ? "WDT" : "", fraza)
		|| CzyPasuje(CzyWNT ? "WNT" : "", fraza)
		|| CzyPasuje(Format(ProceduraMarzy), fraza)
		|| CzyPasuje(OpisZdarzenia, fraza)
		|| CzyPasuje(CzyKSeF ? "KSeF" : "", fraza)
		|| CzyPasuje(NumerKSeF, fraza)
		|| CzyPasuje(DataKSeF ?? default, fraza)
		;

	public Faktura PrzygotujKorekte(Baza baza)
	{
		var bazowa = this;

		while (bazowa.FakturaKorygujacaRef.IsNotNull)
		{
			bazowa = baza.Znajdz(bazowa.FakturaKorygujacaRef);
		}

		var korekta = new Faktura();
		baza.Zapisz(korekta);
		if (bazowa.Rodzaj == RodzajFaktury.Sprzedaż || bazowa.Rodzaj == RodzajFaktury.KorektaSprzedaży) korekta.Rodzaj = RodzajFaktury.KorektaSprzedaży;
		else if (bazowa.Rodzaj == RodzajFaktury.Rachunek) korekta.Rodzaj = RodzajFaktury.KorektaRachunku;
		else if (bazowa.Rodzaj == RodzajFaktury.Zakup || bazowa.Rodzaj == RodzajFaktury.KorektaZakupu) korekta.Rodzaj = RodzajFaktury.KorektaZakupu;
		else if (bazowa.Rodzaj == RodzajFaktury.VatMarża || bazowa.Rodzaj == RodzajFaktury.KorektaVatMarży) korekta.Rodzaj = RodzajFaktury.KorektaVatMarży;
		else if (bazowa.Rodzaj == RodzajFaktury.Zaliczka || bazowa.Rodzaj == RodzajFaktury.KorektaZaliczki) korekta.Rodzaj = RodzajFaktury.KorektaZaliczki;
		else if (bazowa.Rodzaj == RodzajFaktury.Rozliczenie || bazowa.Rodzaj == RodzajFaktury.KorektaRozliczenia) korekta.Rodzaj = RodzajFaktury.KorektaRozliczenia;
		else throw new ApplicationException($"Nie można korygować faktury {bazowa.Rodzaj}.");
		korekta.DataSprzedazy = bazowa.DataSprzedazy;
		korekta.FakturaKorygowanaRef = bazowa;
		korekta.FakturaPierwotnaRef = bazowa.FakturaPierwotnaRef.IsNull ? bazowa : bazowa.FakturaPierwotnaRef;
		korekta.NIPSprzedawcy = bazowa.NIPSprzedawcy;
		korekta.NazwaSprzedawcy = bazowa.NazwaSprzedawcy;
		korekta.DaneSprzedawcy = bazowa.DaneSprzedawcy;
		korekta.NIPNabywcy = bazowa.NIPNabywcy;
		korekta.NazwaNabywcy = bazowa.NazwaNabywcy;
		korekta.DaneNabywcy = bazowa.DaneNabywcy;
		korekta.RachunekBankowy = bazowa.RachunekBankowy;
		korekta.UwagiPubliczne = bazowa.UwagiPubliczne;
		korekta.KursWaluty = bazowa.KursWaluty;
		korekta.OpisSposobuPlatnosci = bazowa.OpisSposobuPlatnosci;
		korekta.SprzedawcaRef = bazowa.SprzedawcaRef;
		korekta.NabywcaRef = bazowa.NabywcaRef;
		korekta.WalutaRef = bazowa.WalutaRef;
		korekta.SposobPlatnosciRef = bazowa.SposobPlatnosciRef;
		korekta.ProcentVatNaliczonego = bazowa.ProcentVatNaliczonego;
		korekta.ProcentKosztow = bazowa.ProcentKosztow;
		korekta.CzyWartosciReczne = bazowa.CzyWartosciReczne;
		korekta.CzyTP = bazowa.CzyTP;
		korekta.CzyZakupSrodkowTrwalych = bazowa.CzyZakupSrodkowTrwalych;
		korekta.CzyWDT = bazowa.CzyWDT;
		korekta.CzyWNT = bazowa.CzyWNT;
		korekta.ProceduraMarzy = bazowa.ProceduraMarzy;
		korekta.OpisZdarzenia = bazowa.OpisZdarzenia;
		korekta.KwotaZaliczkiPrzedKorekta = bazowa.CzyZaliczka ? bazowa.KwotaZaliczkiPrzedKorekta + bazowa.RazemBrutto : 0m;

		bazowa.FakturaKorygujacaRef = korekta;

		var dodatkowePodmioty = baza.DodatkowePodmioty.Where(dodatkowyPodmiot => dodatkowyPodmiot.FakturaId == Id).ToList();
		foreach (var dodatkowyPodmiot in dodatkowePodmioty)
		{
			dodatkowyPodmiot.Id = 0;
			dodatkowyPodmiot.FakturaRef = korekta;
		}
		baza.Zapisz(dodatkowePodmioty);

		var starePozycje = baza.PozycjeFaktur.Where(pozycja => pozycja.FakturaId == bazowa.Id).ToList();
		var nowePozycje = new List<PozycjaFaktury>();
		foreach (var staraPozycja in starePozycje)
		{
			if (staraPozycja.CzyPrzedKorekta) continue;

			var pozycjaPrzed = new PozycjaFaktury();
			pozycjaPrzed.FakturaId = korekta.Id;
			pozycjaPrzed.TowarId = staraPozycja.TowarId;
			pozycjaPrzed.Opis = staraPozycja.Opis;
			pozycjaPrzed.CenaNetto = staraPozycja.CenaNetto;
			pozycjaPrzed.CenaVat = staraPozycja.CenaVat;
			pozycjaPrzed.CenaBrutto = staraPozycja.CenaBrutto;
			pozycjaPrzed.Ilosc = -staraPozycja.Ilosc;
			pozycjaPrzed.WartoscNetto = -staraPozycja.WartoscNetto;
			pozycjaPrzed.WartoscVat = -staraPozycja.WartoscVat;
			pozycjaPrzed.WartoscBrutto = -staraPozycja.WartoscBrutto;
			pozycjaPrzed.CzyWedlugCenBrutto = staraPozycja.CzyWedlugCenBrutto;
			pozycjaPrzed.CzyWartosciReczne = staraPozycja.CzyWartosciReczne;
			pozycjaPrzed.StawkaVatRef = staraPozycja.StawkaVatRef;
			pozycjaPrzed.JednostkaMiaryRef = staraPozycja.JednostkaMiaryRef;
			pozycjaPrzed.GTU = staraPozycja.GTU;
			pozycjaPrzed.StawkaRyczaltu = staraPozycja.StawkaRyczaltu;
			pozycjaPrzed.RabatProcent = staraPozycja.RabatProcent;
			pozycjaPrzed.RabatCena = staraPozycja.RabatCena;
			pozycjaPrzed.RabatWartosc = staraPozycja.RabatWartosc;
			pozycjaPrzed.CenaZakupuDlaMarzy = staraPozycja.CenaZakupuDlaMarzy;
			pozycjaPrzed.CzyPrzedKorekta = true;
			pozycjaPrzed.LP = staraPozycja.LP;
			nowePozycje.Add(pozycjaPrzed);

			var pozycjaPo = new PozycjaFaktury();
			pozycjaPo.FakturaId = korekta.Id;
			pozycjaPo.TowarId = staraPozycja.TowarId;
			pozycjaPo.Opis = staraPozycja.Opis;
			pozycjaPo.CenaNetto = staraPozycja.CenaNetto;
			pozycjaPo.CenaVat = staraPozycja.CenaVat;
			pozycjaPo.CenaBrutto = staraPozycja.CenaBrutto;
			pozycjaPo.Ilosc = staraPozycja.Ilosc;
			pozycjaPo.WartoscNetto = staraPozycja.WartoscNetto;
			pozycjaPo.WartoscVat = staraPozycja.WartoscVat;
			pozycjaPo.WartoscBrutto = staraPozycja.WartoscBrutto;
			pozycjaPo.CzyWedlugCenBrutto = staraPozycja.CzyWedlugCenBrutto || CzyZaliczka;
			pozycjaPo.CzyWartosciReczne = staraPozycja.CzyWartosciReczne;
			pozycjaPo.StawkaVatRef = staraPozycja.StawkaVatRef;
			pozycjaPo.JednostkaMiaryRef = staraPozycja.JednostkaMiaryRef;
			pozycjaPo.GTU = staraPozycja.GTU;
			pozycjaPo.StawkaRyczaltu = staraPozycja.StawkaRyczaltu;
			pozycjaPo.RabatProcent = staraPozycja.RabatProcent;
			pozycjaPo.RabatCena = staraPozycja.RabatCena;
			pozycjaPo.RabatWartosc = staraPozycja.RabatWartosc;
			pozycjaPo.CenaZakupuDlaMarzy = staraPozycja.CenaZakupuDlaMarzy;
			pozycjaPo.CzyPrzedKorekta = false;
			pozycjaPo.LP = staraPozycja.LP;
			nowePozycje.Add(pozycjaPo);
		}

		baza.Zapisz(nowePozycje);
		baza.Zapisz(bazowa);

		return korekta;
	}

	public Faktura PrzygotujPodobna(Baza baza)
	{
		var nowaFaktura = new Faktura();
		baza.Zapisz(nowaFaktura);

		var sposobPlatnosci = baza.ZnajdzLubNull(SposobPlatnosciRef);
		if (!Numerator.HasValue) nowaFaktura.Numer = Numer;
		nowaFaktura.Rodzaj = Rodzaj;
		if (!nowaFaktura.CzySprzedaz)
		{
			nowaFaktura.NIPSprzedawcy = NIPSprzedawcy;
			nowaFaktura.NazwaSprzedawcy = NazwaSprzedawcy;
			nowaFaktura.DaneSprzedawcy = DaneSprzedawcy;
			nowaFaktura.SprzedawcaRef = SprzedawcaRef;
		}
		if (!nowaFaktura.CzyZakup)
		{
			nowaFaktura.NIPNabywcy = NIPNabywcy;
			nowaFaktura.NazwaNabywcy = NazwaNabywcy;
			nowaFaktura.DaneNabywcy = DaneNabywcy;
			nowaFaktura.NabywcaRef = NabywcaRef;
		}
		nowaFaktura.RachunekBankowy = RachunekBankowy;
		nowaFaktura.UwagiPubliczne = UwagiPubliczne;
		nowaFaktura.UwagiWewnetrzne = UwagiWewnetrzne;
		nowaFaktura.KursWaluty = KursWaluty;
		nowaFaktura.OpisSposobuPlatnosci = OpisSposobuPlatnosci;
		nowaFaktura.WalutaRef = WalutaRef;
		nowaFaktura.SposobPlatnosciRef = SposobPlatnosciRef;
		nowaFaktura.ProcentVatNaliczonego = ProcentVatNaliczonego;
		nowaFaktura.ProcentKosztow = ProcentKosztow;
		nowaFaktura.CzyWartosciReczne = CzyWartosciReczne;
		nowaFaktura.CzyTP = CzyTP;
		nowaFaktura.CzyZakupSrodkowTrwalych = CzyZakupSrodkowTrwalych;
		nowaFaktura.CzyWDT = CzyWDT;
		nowaFaktura.CzyWNT = CzyWNT;
		nowaFaktura.ProceduraMarzy = ProceduraMarzy;
		nowaFaktura.OpisZdarzenia = OpisZdarzenia;

		if (sposobPlatnosci != null) nowaFaktura.TerminPlatnosci = nowaFaktura.DataWystawienia.AddDays(sposobPlatnosci.LiczbaDni);

		var dodatkowePodmioty = baza.DodatkowePodmioty.Where(dodatkowyPodmiot => dodatkowyPodmiot.FakturaId == Id).ToList();
		foreach (var dodatkowyPodmiot in dodatkowePodmioty)
		{
			dodatkowyPodmiot.Id = 0;
			dodatkowyPodmiot.FakturaRef = nowaFaktura;
		}
		baza.Zapisz(dodatkowePodmioty);

		var starePozycje = baza.PozycjeFaktur.Where(pozycja => pozycja.FakturaId == Id).ToList();
		var nowePozycje = new List<PozycjaFaktury>();
		foreach (var staraPozycja in starePozycje)
		{
			if (staraPozycja.CzyPrzedKorekta) continue;

			var nowaPozycja = staraPozycja.PrzygotujPodobna();
			nowaPozycja.LP = nowePozycje.Count + 1;
			nowaPozycja.FakturaId = nowaFaktura.Id;
			nowePozycje.Add(nowaPozycja);
		}

		baza.Zapisz(nowePozycje);

		return nowaFaktura;
	}

	private string uwagiNabywcy = "";
	private string uwagiSprzedawcy = "";

	public void UstawSprzedawce(Kontrahent kontrahent)
	{
		SprzedawcaRef = kontrahent;
		NIPSprzedawcy = kontrahent.NIP;
		NazwaSprzedawcy = kontrahent.PelnaNazwaLubNazwa;
		DaneSprzedawcy = kontrahent.AdresRejestrowy;
		RachunekBankowy = kontrahent.RachunekBankowy;
		NazwaBanku = kontrahent.NazwaBanku;
		if (CzySprzedaz)
		{
			if (!String.IsNullOrWhiteSpace(uwagiSprzedawcy)) UwagiPubliczne = (UwagiPubliczne ?? "").Replace(uwagiSprzedawcy, "").Trim('\r', '\n');
			if (!String.IsNullOrWhiteSpace(kontrahent.UwagiPubliczne))
			{
				uwagiSprzedawcy = kontrahent.UwagiPubliczne.Trim('\r', '\n');
				UwagiPubliczne = (uwagiSprzedawcy + "\r\n" + UwagiPubliczne).Trim('\r', '\n');
			}
		}
	}

	public void UstawNabywce(Kontrahent kontrahent)
	{
		NabywcaRef = kontrahent;
		NIPNabywcy = kontrahent.NIP;
		NazwaNabywcy = kontrahent.PelnaNazwaLubNazwa;
		DaneNabywcy = kontrahent.AdresRejestrowy;
		CzyTP = kontrahent.CzyTP;
		if (CzySprzedaz)
		{
			if (!String.IsNullOrWhiteSpace(uwagiNabywcy)) UwagiPubliczne = (UwagiPubliczne ?? "").Replace(uwagiNabywcy, "").Trim('\r', '\n');
			if (!String.IsNullOrWhiteSpace(kontrahent.UwagiPubliczne))
			{
				uwagiNabywcy = kontrahent.UwagiPubliczne.Trim('\r', '\n');
				UwagiPubliczne = (UwagiPubliczne + "\r\n" + uwagiNabywcy).Trim('\r', '\n');
			}
		}
	}

	public void UstawSposobPlatnosci(SposobPlatnosci sposobPlatnosci)
	{
		SposobPlatnosciRef = sposobPlatnosci;
		OpisSposobuPlatnosci = sposobPlatnosci.Nazwa;
		if (CzySprzedaz || !CzyKSeF) TerminPlatnosci = DataWystawienia.AddDays(sposobPlatnosci.LiczbaDni);
	}

	public string PodstawPolaWysylki(string szablon)
	{
		return szablon
			.Replace("[NUMER]", Numer)
			.Replace("[DATA]", DataSprzedazy.ToString(UI.Wyglad.FormatDaty))
			.Replace("[DATA-SPRZEDAZY]", DataSprzedazy.ToString(UI.Wyglad.FormatDaty))
			.Replace("[DATA-WYSTAWIENIA]", DataWystawienia.ToString(UI.Wyglad.FormatDaty))
			.Replace("[TERMIN-PLATNOSCI]", TerminPlatnosci.ToString(UI.Wyglad.FormatDaty))
			.Replace("[SPRZEDAWCA-NAZWA]", NazwaSprzedawcy)
			.Replace("[SPRZEDAWCA-ADRES]", DaneSprzedawcy)
			.Replace("[SPRZEDAWCA-NIP]", NIPSprzedawcy)
			.Replace("[SPRZEDAWCA-EMAIL]", Sprzedawca?.EMail)
			.Replace("[NABYWCA-NAZWA]", NazwaNabywcy)
			.Replace("[NABYWCA-ADRES]", DaneNabywcy)
			.Replace("[NABYWCA-NIP]", NIPNabywcy)
			.Replace("[NABYWCA-EMAIL]", Nabywca?.EMail)
			.Replace("[KWOTA-NETTO]", RazemNetto.ToString(UI.Wyglad.FormatKwoty))
			.Replace("[KWOTA-BRUTTO]", RazemBrutto.ToString(UI.Wyglad.FormatKwoty))
			.Replace("[KWOTA-VAT]", RazemVat.ToString(UI.Wyglad.FormatKwoty))
			.Replace("[WALUTA]", WalutaFmt)
			.Replace("[UWAGI]", UwagiPubliczne)
			.Replace("[RACHUNEK]", RachunekBankowy)
			;
	}
}

public enum RodzajFaktury
{
	Sprzedaż,
	Zakup,
	KorektaSprzedaży,
	KorektaZakupu,
	Proforma,
	DowódWewnętrzny,
	Usunięta,
	VatMarża,
	KorektaVatMarży,
	Rachunek,
	KorektaRachunku,
	Zaliczka,
	KorektaZaliczki,
	Rozliczenie,
	KorektaRozliczenia
}

public enum ProceduraMarży
{
	NieDotyczy,
	TowaryUżywane,
	DziełaSztuki,
	BiuraPodróży,
	PrzedmiotyKolekcjonerskie
}

public enum SkutekKorekty
{
	NieDotyczy,
	DataFakturyPierwotnej,
	DataFakturyKorygującej
}