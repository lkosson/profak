#define nLOG_SQL
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ProFak.DB;

public class Baza : DbContext
{
	public static string NazwaKataloguProgramu => "ProFak";
	public static string NazwaPlikuBazy => "profak.sqlite3";
	public static string NazwaOdnosnikaDoBazy => "baza.txt";
	public static string NazwaKataloguKopiiZapasowych => "Kopie zapasowe";
	public static string PrywatnyKatalog => Environment.GetFolderPath(OperatingSystem.IsLinux() ? Environment.SpecialFolder.LocalApplicationData : Environment.SpecialFolder.ApplicationData);
	public static string PublicznyKatalog => OperatingSystem.IsLinux() ? "/var/lib" : Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
	public static string LokalnyKatalog => Directory.Exists(LokalnyKatalogPietroWyzej) ? LokalnyKatalogPietroWyzej : Path.GetDirectoryName(Environment.ProcessPath)!;
	public static string LokalnyKatalogPietroWyzej => Path.Combine(Path.GetDirectoryName(Environment.ProcessPath)!, "../data");
	public static string PrywatnaSciezka => Path.Combine(PrywatnyKatalog, NazwaKataloguProgramu, NazwaPlikuBazy);
	public static string PublicznaSciezka => Path.Combine(PublicznyKatalog, NazwaKataloguProgramu, NazwaPlikuBazy);
	public static string LokalnaSciezka => Path.Combine(LokalnyKatalog, NazwaPlikuBazy);
	public static string OdnosnikDoBazy => Path.Combine(LokalnyKatalog, NazwaOdnosnikaDoBazy);
	public static string AktywnyKatalog => Path.GetDirectoryName(Sciezka)!;
	public static string KatalogKopiiZapasowych => Path.Combine(AktywnyKatalog, NazwaKataloguKopiiZapasowych);

	public static string? Sciezka { get; set; }

	private static SqliteConnection? bazaTymczasowa;
	private readonly string parametryPolaczenia;

	public IQueryable<DeklaracjaVat> DeklaracjeVat => Set<DeklaracjaVat>();
	public IQueryable<DodatkowyPodmiot> DodatkowePodmioty => Set<DodatkowyPodmiot>();
	public IQueryable<Faktura> Faktury => Set<Faktura>();
	public IQueryable<JednostkaMiary> JednostkiMiar => Set<JednostkaMiary>();
	public IQueryable<KolumnaSpisu> KolumnySpisow => Set<KolumnaSpisu>();
	public IQueryable<Konfiguracja> Konfiguracja => Set<Konfiguracja>();
	public IQueryable<Kontrahent> Kontrahenci => Set<Kontrahent>();
	public IQueryable<Numerator> Numeratory => Set<Numerator>();
	public IQueryable<Plik> Pliki => Set<Plik>();
	public IQueryable<PozycjaFaktury> PozycjeFaktur => Set<PozycjaFaktury>();
	public IQueryable<RachunekKontrahenta> RachunkiKontrahentow => Set<RachunekKontrahenta>();
	public IQueryable<SkladkaZus> SkladkiZus => Set<SkladkaZus>();
	public IQueryable<SposobPlatnosci> SposobyPlatnosci => Set<SposobPlatnosci>();
	public IQueryable<StanMenu> StanyMenu => Set<StanMenu>();
	public IQueryable<StanNumeratora> StanyNumeratorow => Set<StanNumeratora>();
	public IQueryable<StawkaVat> StawkiVat => Set<StawkaVat>();
	public IQueryable<Towar> Towary => Set<Towar>();
	public IQueryable<UrzadSkarbowy> UrzedySkarbowe => Set<UrzadSkarbowy>();
	public IQueryable<Waluta> Waluty => Set<Waluta>();
	public IQueryable<Wplata> Wplaty => Set<Wplata>();
	public IQueryable<Zawartosc> Zawartosci => Set<Zawartosc>();
	public IQueryable<ZaliczkaPit> ZaliczkiPit => Set<ZaliczkaPit>();

	public Baza(string? sciezka)
	{
		parametryPolaczenia = PrzygotujParametryPolaczenia(sciezka ?? Sciezka);
		// Bez rozwiązywania tożsamości ten sam rekord dołączony przez Include (np. waluta kilku faktur) to osobne obiekty.
		// Nie przeszkadza to, bo rekordy porównują się po Id (Rekord<T>.Equals), a Zapisz/Usun dołączają do kontekstu
		// tylko wskazane rekordy, bez obiektów z nimi powiązanych.
		// Nawigacje wypełnia tylko Include - EF nie łączy ze sobą rekordów pobranych tym samym zapytaniem.
		ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
	}

	public Baza()
		: this(null)
	{
	}

	public static void Przygotuj()
	{
		WykonajAutomatycznaKopieBazy();
#if SQLSERVER
		using var baza = new DB.BazaSqlServer();
#else
		using var baza = new DB.Baza();
#endif
#if DEBUG || DEBUG_AVALONIA || DEBUG_QUESTPDF
		// Pełne Migrate() także bez nowych migracji - sprawdza zgodność modelu z migracjami (PendingModelChangesWarning).
		baza.Database.Migrate();
#else
		// Migrate() bez oczekujących migracji i tak buduje model design-time, porównuje go ze snapshotem
		// i zapisuje do bazy blokadę migracji, co przy każdym uruchomieniu kosztuje ok. 0,2-0,3 s.
		if (baza.Database.GetPendingMigrations().Any()) baza.Database.Migrate();
#endif
		DaneStartowe.Zaladuj(baza);
	}

	private static void WykonajAutomatycznaKopieBazy()
	{
		try
		{
			if (String.IsNullOrEmpty(Sciezka) || !File.Exists(Sciezka)) return;
			var sciezkaKopiiDziennej = Sciezka + "~";
			var sciezkaKopiiMiesiecznej = Sciezka + "~~";
			var dzis = DateTime.Now.Date;
			var miesiac = dzis.AddDays(1 - dzis.Day);
			var dataBazy = File.GetLastWriteTime(Sciezka);
			var dataKopiiDziennej = File.Exists(sciezkaKopiiDziennej) ? File.GetLastWriteTime(sciezkaKopiiDziennej) : DateTime.MinValue;
			var dataKopiiMiesiecznej = File.Exists(sciezkaKopiiMiesiecznej) ? File.GetLastWriteTime(sciezkaKopiiMiesiecznej) : DateTime.MinValue;

			if (dataBazy <= dataKopiiDziennej) return;
			if (dzis == dataKopiiDziennej.Date) return;

			if (dataKopiiMiesiecznej < miesiac && dataKopiiDziennej > miesiac)
			{
				File.Delete(sciezkaKopiiMiesiecznej);
				File.Move(sciezkaKopiiDziennej, sciezkaKopiiMiesiecznej);
			}

			WykonajKopie(sciezkaKopiiDziennej);
		}
		catch
		{
		}
	}

	public static void WykonajKopie(string plikDocelowy)
	{
		string? plikNieaktualny = null;
		if (File.Exists(plikDocelowy))
		{
			plikNieaktualny = plikDocelowy + "-del";
			File.Move(plikDocelowy, plikNieaktualny);
		}
		using (var zrodlo = new SqliteConnection(PrzygotujParametryPolaczenia(Sciezka)))
		{
			zrodlo.Open();
			using var cel = new SqliteConnection($"Data Source={plikDocelowy};Pooling=false");
			zrodlo.BackupDatabase(cel);
		}
		if (plikNieaktualny != null) File.Delete(plikNieaktualny);
	}

	public static void UstalSciezkeBazy()
	{
		if (File.Exists(OdnosnikDoBazy)) Sciezka = File.ReadAllLines(OdnosnikDoBazy)[0];
		else if (File.Exists(LokalnaSciezka)) Sciezka = LokalnaSciezka;
		else if (File.Exists(PrywatnaSciezka)) Sciezka = PrywatnaSciezka;
		else if (File.Exists(PublicznaSciezka)) Sciezka = PublicznaSciezka;
	}

	public static void ZapiszOdnosnikDoBazy()
	{
		try
		{
			if (Sciezka == PublicznaSciezka || Sciezka == PrywatnaSciezka || Sciezka == Baza.LokalnaSciezka)
			{
				if (File.Exists(OdnosnikDoBazy)) File.Delete(OdnosnikDoBazy);
			}
			else
			{
				File.WriteAllText(OdnosnikDoBazy, Sciezka);
			}
		}
		catch
		{
		}
	}

	private static string PrzygotujParametryPolaczenia(string? sciezka)
	{
#if SQLSERVER
		return sciezka;
#else
		string polaczenie;
		if (sciezka == null)
		{
			polaczenie = "Data Source=ProFak;Mode=Memory;Cache=Shared";
			if (bazaTymczasowa == null)
			{
				bazaTymczasowa = new SqliteConnection(polaczenie);
				bazaTymczasowa.Open();
			}
		}
		else
		{
			polaczenie = $"Data Source={sciezka}";
		}
		return polaczenie;
#endif
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		base.OnConfiguring(optionsBuilder);
#if SQLSERVER
		optionsBuilder.UseSqlServer(parametryPolaczenia);
#else
		optionsBuilder.UseSqlite(parametryPolaczenia, opts => opts.CommandTimeout(5));
#endif
#if LOG_SQL
		optionsBuilder.EnableSensitiveDataLogging();
		optionsBuilder.LogTo((evt, level) => evt == RelationalEventId.CommandExecuting || evt == RelationalEventId.CommandExecuted, LogCommand);
#endif
	}
#if LOG_SQL
	private void LogCommand(EventData eventData)
	{
		if (eventData.EventId == RelationalEventId.CommandExecuting && eventData is CommandEventData ced)
		{
			Debug.WriteLine($"Uruchamianie polecenia\n{ced.Command.CommandText}");
			if (ced.Command.Parameters.Count > 0) Debug.WriteLine($"Parametry:\n{String.Join("\n", ced.Command.Parameters.Cast<System.Data.Common.DbParameter>().Select(p => p.ParameterName + "='" + p.Value + "'"))}");
		}
		else if (eventData.EventId == RelationalEventId.CommandExecuted && eventData is CommandExecutedEventData ceed)
		{
			Debug.WriteLine($"Polecenie wykonane w {ceed.Duration.TotalMilliseconds} ms");
		}
	}
#endif
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		DB.Model.ProFakModelBuilder.Configure(modelBuilder);
	}

	public void Dodaj<TRekord>(IEnumerable<TRekord> rekordy)
		where TRekord : Rekord<TRekord>
	{
		var set = Set<TRekord>();
		foreach (var rekord in rekordy)
		{
			set.Add(rekord);
		}
		ZapiszZmiany();
	}

	public void Zapisz<TRekord>(TRekord rekord)
		where TRekord : Rekord<TRekord>
		=> Zapisz(new[] { rekord });

	public void Zapisz<TRekord>(IEnumerable<TRekord> rekordy)
		where TRekord : Rekord<TRekord>
	{
		var set = Set<TRekord>();
		foreach (var rekord in rekordy)
		{
			if (rekord.Id <= 0)
			{
				rekord.Id = 0;
				set.Add(rekord);
			}
			else
			{
				Entry(rekord).State = EntityState.Modified;
			}
		}
		ZapiszZmiany();
	}

	public void Zapisz(object rekord)
	{
		Entry(rekord).State = EntityState.Modified;
		ZapiszZmiany();
	}

	public void Usun<TRekord>()
		where TRekord : Rekord<TRekord>
		=> Set<TRekord>().ExecuteDelete();

	public void Usun<TRekord>(TRekord rekord)
		where TRekord : Rekord<TRekord>
		=> Usun(new[] { rekord });

	public void Usun<TRekord>(IEnumerable<TRekord> rekordy)
		where TRekord : Rekord<TRekord>
	{
		// Jak w Usun(object): stan ustawiany tylko dla usuwanych rekordów. RemoveRange dołączałby do kontekstu cały graf
		// (walutę, kontrahenta, pozycje...), w którym ten sam rekord może wystąpić jako kilka obiektów o tym samym kluczu.
		// Powiązane rekordy obsługuje baza (ON DELETE CASCADE / SET NULL / RESTRICT), jedno SaveChanges dla wszystkich rekordów.
		foreach (var rekord in rekordy)
			Entry(rekord).State = EntityState.Deleted;
		ZapiszZmiany();
	}

	public void Usun(object rekord)
	{
		Entry(rekord).State = EntityState.Deleted;
		ZapiszZmiany();
	}

	private void ZapiszZmiany()
	{
		try
		{
			SaveChanges();
		}
		finally
		{
			ChangeTracker.Entries().Where(e => e.Entity != null).ToList().ForEach(e => e.State = EntityState.Detached);
		}
	}

	public void Zablokuj<TRekord>(Ref<TRekord> rekordRef)
		where TRekord : Rekord<TRekord>
	{
#if SQLSERVER
		Database.ExecuteSqlRaw($"SET LOCK_TIMEOUT 1000; SELECT Id FROM {typeof(TRekord).Name} WITH (ROWLOCK, UPDLOCK) WHERE Id={rekordRef.Id}");
#endif
	}

	public void Zablokuj<TRekord>()
		where TRekord : Rekord<TRekord>
	{
#if SQLSERVER
		Database.ExecuteSqlRaw($"SET LOCK_TIMEOUT 1000; SELECT Id FROM {typeof(TRekord).Name} WITH (TABLOCK, UPDLOCK)");
#endif
	}

	public bool CzyZablokowana()
	{
#if !SQLSERVER
		if (Database.CurrentTransaction != null) return false;
		if (Sciezka == null) return false;
		try
		{
			using var connection = new SqliteConnection(PrzygotujParametryPolaczenia(Sciezka));
			connection.Open();
			using (var command = connection.CreateCommand())
			{
				command.CommandText = "BEGIN IMMEDIATE TRANSACTION";
				command.CommandTimeout = -1;
				command.ExecuteNonQuery();
			}
			using (var command = connection.CreateCommand())
			{
				command.CommandText = "ROLLBACK";
				command.ExecuteNonQuery();
			}
		}
		catch (SqliteException se) when (se.SqliteErrorCode == 5)
		{
			return true;
		}
#endif
		return false;
	}

	public TRekord Znajdz<TRekord>(Ref<TRekord> rekordRef)
		where TRekord : Rekord<TRekord>
		=> Set<TRekord>().FirstOrDefault(r => r.Id == rekordRef.Id) ?? throw new ApplicationException($"Nie znaleziono rekordu {rekordRef}.");


	public TRekord? ZnajdzLubNull<TRekord>(Ref<TRekord> rekordRef)
		where TRekord : Rekord<TRekord>
		=> rekordRef.IsNull ? null : Znajdz(rekordRef);

	public IEnumerable<Dictionary<string, object>> Zapytanie(FormattableString zapytanie)
	{
		using var polaczenie = Database.GetDbConnection();
		polaczenie.Open();
		using var polecenie = polaczenie.CreateCommand();
		var nazwyParametrow = new List<string>();
		for (int i = 0; i < zapytanie.ArgumentCount; i++)
		{
			var nazwaParametru = "@P" + i;
			nazwyParametrow.Add(nazwaParametru);
			var wartoscParametru = zapytanie.GetArgument(i);
			if (wartoscParametru == null) wartoscParametru = DBNull.Value;
			var parametr = polecenie.CreateParameter();
			parametr.ParameterName = nazwaParametru;
			parametr.Value = wartoscParametru;
			polecenie.Parameters.Add(parametr);
		}
		var sql = String.Format(zapytanie.Format, nazwyParametrow.ToArray());
		polecenie.CommandText = sql;
		using var reader = polecenie.ExecuteReader();
		var wynik = new List<Dictionary<string, object>>();
		while (reader.Read())
		{
			var wiersz = new Dictionary<string, object>();
			for (int i = 0; i < reader.FieldCount; i++)
			{
				wiersz[reader.GetName(i)] = reader.GetValue(i);
			}
			wynik.Add(wiersz);
		}
		return wynik;
	}

	public static void ZamknijPolaczenia()
	{
		SqliteConnection.ClearAllPools();
	}
}
#if SQLSERVER
class BazaSqlServer : Baza
{
}
#endif
