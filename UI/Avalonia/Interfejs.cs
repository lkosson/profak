#if AVALONIA
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Simple;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace ProFak.UI;

class Interfejs
{
	private static Application application = default!;
	private static Window? aktywneOkno;
	public static IStorageProvider StorageProvider => aktywneOkno?.StorageProvider ?? new Window().StorageProvider;

	public static void Przygotuj()
	{
		if (application != null) return;
		var appBuilder = AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();
		application = appBuilder.Instance!;
		application.Styles.Add(new SimpleTheme());
		application.Styles.Add(new StyleInclude(new Uri("avares://ProFak")) { Source = new Uri("avares://Avalonia.Controls.DataGrid/Themes/Simple.xaml") });

		// Kolory zależne od motywu (jasny/ciemny) - wybierane przez Avalonia na podstawie ustawień systemu.
		application.Resources.ThemeDictionaries[ThemeVariant.Light] = new ResourceDictionary
		{
			["ProFakTloWiersza"] = Brushes.White,
			["ProFakZnacznikCheckboxa"] = Brushes.Black,
		};
		application.Resources.ThemeDictionaries[ThemeVariant.Dark] = new ResourceDictionary
		{
			["ProFakTloWiersza"] = new SolidColorBrush(TColor.FromRgb(30, 30, 30)),
			["ProFakZnacznikCheckboxa"] = Brushes.White,
		};

		var stylCheckbox = new Style(x => x.OfType<TCheckBox>().Class(":checked").Template().OfType<Avalonia.Controls.Shapes.Path>());
		stylCheckbox.Setters.Add(new Setter(Shape.FillProperty, new DynamicResourceExtension("ProFakZnacznikCheckboxa")));
		application.Styles.Add(stylCheckbox);

		var stylDataGridWybrany = new Style(x => x.OfType<DataGridRow>().Template().OfType<Rectangle>().Name("BackgroundRectangle"));
		stylDataGridWybrany.Setters.Add(new Setter(Shape.FillProperty, new SolidColorBrush(TColor.FromRgb(50, 160, 245))));
		application.Styles.Add(stylDataGridWybrany);

		var stylDataGridTlo = new Style(x => x.OfType<DataGridRow>());
		stylDataGridTlo.Setters.Add(new Setter(DataGridRow.BackgroundProperty, new DynamicResourceExtension("ProFakTloWiersza")));
		application.Styles.Add(stylDataGridTlo);

		var stylDatePicker = new Style(x => x.OfType<CalendarDatePicker>().Template().OfType<TTextBox>().Name("PART_TextBox"));
		stylDatePicker.Setters.Add(new Setter(TTextBox.MarginProperty, new TPadding(0, 0, 6, 0)));
		application.Styles.Add(stylDatePicker);
	}

	public static bool CzyCiemnyMotyw => application.ActualThemeVariant == ThemeVariant.Dark;

	/// <summary>
	/// Dopasowuje kolor tekstu wyróżnienia do motywu. Kolory zdefiniowane dla jasnego tła
	/// (np. ciemnoczerwony, granatowy, jasnoszary dla archiwalnych) w ciemnym motywie mają
	/// odwróconą jasność (nie mniejszą niż 70%, żeby były czytelne na ciemnym tle),
	/// z zachowaniem odcienia i nasycenia.
	/// </summary>
	public static TColor KolorDlaMotywu(TColor kolor)
	{
		if (!CzyCiemnyMotyw) return kolor;
		var hsl = kolor.ToHsl();
		var jasnosc = Math.Max(1 - hsl.L, 0.7);
		return new HslColor(hsl.A, hsl.H, hsl.S, jasnosc).ToRgb();
	}

	public static void Wyswietl(Window okno)
	{
		var poprzednieOkno = aktywneOkno;
		aktywneOkno = okno;
		try
		{
			if (poprzednieOkno != null) okno.ShowDialog(poprzednieOkno);
			application.Run(okno);
		}
		finally
		{
			aktywneOkno = poprzednieOkno;
		}
	}

	public static T Uruchom<T>(Task<T> zadanie)
	{
		var cts = new CancellationTokenSource();
		zadanie.ContinueWith(delegate { cts.Cancel(); });
		application.Run(cts.Token);
		return zadanie.GetAwaiter().GetResult();
	}
}
#endif
