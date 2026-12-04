using Microsoft.EntityFrameworkCore;

namespace ProFak.DB;

public class ZaliczkaPit : Rekord<ZaliczkaPit>
{
	public DateTime Miesiac { get; set; } = DateTime.Now.Date.AddDays(1 - DateTime.Now.Day).AddMonths(-1);

	public decimal Przychody { get; set; }
	public decimal Koszty { get; set; }
	public decimal SkladkiZus { get; set; }
	public decimal Podatek { get; set; }
	public decimal Przeniesiony { get; set; }
	public decimal DoPrzeniesienia { get; set; }
	public decimal DoWplaty { get; set; }

	public string MiesiacFmt => Miesiac.ToString("MM/yyyy");

	public List<Faktura> Faktury { get; set; } = default!;

	public void WybierzFaktury(Baza baza)
	{
		var nieaktualneFaktury = baza.Faktury.Where(faktura => faktura.ZaliczkaPitId == Id).ToDictionary(faktura => faktura.Ref);
		var zmienioneFaktury = new List<Faktura>();
		var poczatekRoku = new DateTime(Miesiac.Year, 1, 1);
		var dataGraniczna = Miesiac.Date.AddDays(1 - Miesiac.Day).AddMonths(1);

		var faktury = baza.Faktury
			.Where(faktura => (faktura.DataSprzedazy >= poczatekRoku || faktura.DataWystawienia >= poczatekRoku)
				&& (faktura.DataSprzedazy < dataGraniczna || faktura.DataWystawienia < dataGraniczna)
				&& faktura.Rodzaj != RodzajFaktury.Usunięta
				&& faktura.Rodzaj != RodzajFaktury.Zaliczka
				&& faktura.Rodzaj != RodzajFaktury.KorektaZaliczki
				&& faktura.Rodzaj != RodzajFaktury.Proforma
				&& (faktura.ZaliczkaPitId == null || faktura.ZaliczkaPitId == Id))
			.ToList()
			.Where(faktura => (faktura.CzySprzedaz && faktura.DataSprzedazy < dataGraniczna) || (faktura.CzyZakup && faktura.DataWystawienia < dataGraniczna))
			.ToList();

		foreach (var faktura in faktury)
		{
			if (!nieaktualneFaktury.Remove(faktura))
			{
				faktura.ZaliczkaPitRef = this;
				zmienioneFaktury.Add(faktura);
			}
		}

		foreach (var faktura in nieaktualneFaktury.Values)
		{
			faktura.ZaliczkaPitRef = default;
			zmienioneFaktury.Add(faktura);
		}

		baza.Zapisz(zmienioneFaktury);
	}

	public void Przelicz(Baza baza)
	{
		var podmiot = baza.Kontrahenci.FirstOrDefault(kontrahent => kontrahent.CzyPodmiot);
		if (podmiot == null || !podmiot.FormaOpodatkowania.HasValue) throw new ApplicationException("Przed wyliczeniem zaliczki PIT należy uzupełnić formę opodatkowania firmy.");

		Przychody = 0;
		Koszty = 0;
		SkladkiZus = 0;
		Podatek = 0;
		Przeniesiony = 0;
		DoPrzeniesienia = 0;
		DoWplaty = 0;

		var poczatekRoku = new DateTime(Miesiac.Year, 1, 1);
		var dataKoncowa = Miesiac.Date.AddDays(1 - Miesiac.Day).AddMonths(1);

		var poprzednieZaliczki = baza.ZaliczkiPit
			.Where(zaliczka => zaliczka.Miesiac < Miesiac && zaliczka.Miesiac >= poczatekRoku)
			.OrderBy(zaliczka => zaliczka.Miesiac)
			.ToList();

		var skladkiZus = baza.SkladkiZus
			.Where(skladka => skladka.Miesiac >= poczatekRoku.AddMonths(-1) && skladka.Miesiac < dataKoncowa.AddMonths(-1))
			.ToList();

		var faktury = baza.Faktury
			.Where(faktura => poprzednieZaliczki.Contains(faktura.ZaliczkaPit!) || faktura.ZaliczkaPitId == Id)
			.Include(faktura => faktura.Pozycje)
			.Include(faktura => faktura.Zaliczki)
			.ToList();

		var podstawaZdrowotna = 0m;

		foreach (var skladkaZus in skladkiZus)
		{
			SkladkiZus += skladkaZus.OdliczenieOdDochodu;
			podstawaZdrowotna += skladkaZus.PodstawaZdrowotne;
		}

		if (podmiot.FormaOpodatkowania == FormaOpodatkowania.Ryczałt)
		{
			var przychodyWedlugStawki = new Dictionary<decimal, decimal>();
			foreach (var faktura in faktury)
			{
				if (!faktura.CzySprzedaz) continue;
				if (faktura.CzyZaliczka) continue;
				foreach (var pozycja in faktura.Pozycje)
				{
					if (!pozycja.StawkaRyczaltu.HasValue) throw new ApplicationException($"Pozycja {pozycja.LP} na fakturze {faktura.Numer} nie ma ustawionej stawki ryczałtu.");
					var stawka = pozycja.StawkaRyczaltu.Value;
					Przychody += pozycja.WartoscNetto;
					przychodyWedlugStawki[stawka] = przychodyWedlugStawki.GetValueOrDefault(stawka) + pozycja.WartoscNetto;
				}
			}
			foreach (var (stawka, przychod) in przychodyWedlugStawki)
			{
				var udzialProcentowy = Przychody == 0 ? 0m : przychod / Przychody;
				var podstawa = przychod - SkladkiZus * udzialProcentowy;
				if (podstawa > 0) Podatek += (podstawa * stawka / 100).Zaokragl(0);
			}
		}
		else
		{
			foreach (var faktura in faktury)
			{
				if (faktura.CzyZakup) Koszty += faktura.Koszty;
				if (faktura.CzySprzedaz)
				{
					if (faktura.CzyZaliczka) continue;
					Przychody += faktura.RazemNetto;
					if (faktura.CzyRozliczenie)
					{
						foreach (var zaliczka in faktura.Zaliczki)
							Przychody += zaliczka.RazemNetto;
					}
				}
			}

			if (podmiot.FormaOpodatkowania == FormaOpodatkowania.Liniowy)
			{
				var podstawa = Przychody - Koszty - SkladkiZus;
				Podatek = (podstawa * 0.19m).Zaokragl(0);
			}
			else if (podmiot.FormaOpodatkowania == FormaOpodatkowania.Skala)
			{
				var podstawa = Przychody - Koszty - SkladkiZus;

				if (podstawa <= 30000) Podatek = 0;
				else if (podstawa <= 120000) Podatek = (podstawa * 0.12m - 3600.00m).Zaokragl(0);
				else Podatek = 10800.00m + ((podstawa - 120000) * 0.32m).Zaokragl(0);
			}
			else if (podmiot.FormaOpodatkowania == FormaOpodatkowania.DziałalnośćNierejestrowana)
			{
				Podatek = 0m;
			}

			if (Miesiac.Year < 2022) Podatek -= (podstawaZdrowotna * 0.09m * 0.0775m).Zaokragl(0);
		}

		foreach (var poprzedniaZaliczka in poprzednieZaliczki)
		{
			Przychody -= poprzedniaZaliczka.Przychody;
			Koszty -= poprzedniaZaliczka.Koszty;
			SkladkiZus -= poprzedniaZaliczka.SkladkiZus;
			Podatek -= poprzedniaZaliczka.Podatek;
			Przeniesiony = poprzedniaZaliczka.DoPrzeniesienia;
		}

		DoWplaty = Podatek - Przeniesiony;
		if (DoWplaty < 0)
		{
			DoPrzeniesienia = -DoWplaty;
			DoWplaty = 0;
			if (Podatek < 0) Podatek = 0;
		}
	}
}
