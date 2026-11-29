using ProFak.DB;
using System.Net;
using System.Text.Json;

namespace ProFak.IO;

public class NBP
{
	public static async Task<decimal> PobierzSredniKursWaluty(Waluta? waluta, DateTime data, CancellationToken cancellationToken)
	{
		if (waluta == null || waluta.CzyDomyslna) return 1;
		// Tabele A są publikowane w dni robocze - weekendy i święta ustawowo wolne od pracy przesuwają datę wstecz.
		data = DniWolneOdPracy.OstatniDzienRoboczy(data);
		if (data > DateTime.Today) throw new ApplicationException($"Kurs NBP waluty {waluta.Skrot} z dnia {data:d} nie jest jeszcze dostępny.");
		var url = $"https://api.nbp.pl/api/exchangerates/rates/a/{waluta.Skrot}/{data:yyyy-MM-dd}/";
		using var client = new HttpClient();
		string wynik;
		try
		{
			wynik = await client.GetStringAsync(url, cancellationToken);
		}
		catch (HttpRequestException exc) when (exc.StatusCode == HttpStatusCode.NotFound)
		{
			var powod = data == DateTime.Today ? " Dzisiejsza tabela jest publikowana w dni robocze około południa." : "";
			throw new ApplicationException($"NBP nie opublikował kursu waluty {waluta.Skrot} z dnia {data:d}.{powod}", exc);
		}
		var json = JsonDocument.Parse(wynik);
		var rates = json.RootElement.GetProperty("rates");
		if (rates.GetArrayLength() == 0) throw new ApplicationException($"Brak kursu dla waluty {waluta}.");
		var rate = rates[0];
		if (!rate.TryGetProperty("mid", out var mid)) throw new ApplicationException($"Nieprawidłowa struktura odpowiedzi dla waluty {waluta}.");
		return mid.GetDecimal();
	}
}
