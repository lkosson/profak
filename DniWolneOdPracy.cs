namespace ProFak;

/// <summary>
/// Dni ustawowo wolne od pracy w Polsce (ustawa z dnia 18 stycznia 1951 r. o dniach wolnych od pracy, art. 1):
/// niedziele oraz święta wymienione w ustawie. Soboty nie są dniami ustawowo wolnymi, ale nie są też
/// dniami roboczymi w rozumieniu NBP (tabele kursów publikowane są od poniedziałku do piątku).
/// </summary>
static class DniWolneOdPracy
{
	public static bool CzySwieto(DateTime dzien)
	{
		dzien = dzien.Date;
		var rok = dzien.Year;
		switch ((dzien.Month, dzien.Day))
		{
			case (1, 1):   // Nowy Rok
			case (5, 1):   // Święto Państwowe
			case (5, 3):   // Święto Narodowe Trzeciego Maja
			case (8, 15):  // Wniebowzięcie Najświętszej Maryi Panny
			case (11, 1):  // Wszystkich Świętych
			case (11, 11): // Narodowe Święto Niepodległości
			case (12, 25): // pierwszy dzień Bożego Narodzenia
			case (12, 26): // drugi dzień Bożego Narodzenia
				return true;
			case (1, 6):   // Święto Trzech Króli - od 2011 r.
				return rok >= 2011;
			case (12, 24): // Wigilia Bożego Narodzenia - od 2025 r. (Dz.U. 2024 poz. 1965)
				return rok >= 2025;
		}
		var wielkanoc = Wielkanoc(rok);
		return dzien == wielkanoc                 // pierwszy dzień Wielkiej Nocy
			|| dzien == wielkanoc.AddDays(1)      // drugi dzień Wielkiej Nocy
			|| dzien == wielkanoc.AddDays(49)     // Zielone Świątki
			|| dzien == wielkanoc.AddDays(60);    // Boże Ciało
	}

	/// <summary>Dzień roboczy: od poniedziałku do piątku, z wyjątkiem świąt ustawowo wolnych od pracy.</summary>
	public static bool CzyDzienRoboczy(DateTime dzien)
		=> dzien.DayOfWeek != DayOfWeek.Saturday && dzien.DayOfWeek != DayOfWeek.Sunday && !CzySwieto(dzien);

	/// <summary>Podany dzień, jeśli jest roboczy, albo najbliższy wcześniejszy dzień roboczy.</summary>
	public static DateTime OstatniDzienRoboczy(DateTime dzien)
	{
		dzien = dzien.Date;
		while (!CzyDzienRoboczy(dzien)) dzien = dzien.AddDays(-1);
		return dzien;
	}

	/// <summary>Data Wielkanocy w kalendarzu gregoriańskim (algorytm Meeusa/Jonesa/Butchera).</summary>
	public static DateTime Wielkanoc(int rok)
	{
		int a = rok % 19, b = rok / 100, c = rok % 100, d = b / 4, e = b % 4;
		int f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - d - g + 15) % 30;
		int i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7, m = (a + 11 * h + 22 * l) / 451;
		int miesiac = (h + l - 7 * m + 114) / 31, dzien = (h + l - 7 * m + 114) % 31 + 1;
		return new DateTime(rok, miesiac, dzien);
	}
}
