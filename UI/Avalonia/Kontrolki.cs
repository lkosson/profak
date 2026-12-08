#if AVALONIA
global using TControl = Avalonia.Controls.Control;
global using TLabel = Avalonia.Controls.Label;
global using TLinkLabel = Avalonia.Controls.HyperlinkButton;
global using TText = Avalonia.Controls.TextBlock;
global using TButton = Avalonia.Controls.Button;
global using TTextBox = Avalonia.Controls.TextBox;
global using TTextArea = Avalonia.Controls.TextBox;
global using TCheckBox = Avalonia.Controls.CheckBox;
global using TRadioButton = Avalonia.Controls.RadioButton;
global using TNumericUpDown = Avalonia.Controls.NumericUpDown;
global using TComboBox = Avalonia.Controls.ComboBox;
global using TSuggestBox = Avalonia.Controls.AutoCompleteBox;
global using TListBox = Avalonia.Controls.ListBox;
global using TMenu = Avalonia.Controls.ContextMenu;
global using TMenuItem = Avalonia.Controls.MenuItem;
global using TDatePicker = Avalonia.Controls.CalendarDatePicker;
global using TProgressBar = Avalonia.Controls.ProgressBar;
global using TContextMenu = Avalonia.Controls.ContextMenu;
global using TTabPage = Avalonia.Controls.TabItem;
global using TPadding = Avalonia.Thickness;
global using TDataGrid = Avalonia.Controls.DataGrid;
global using TDataGridColumn = Avalonia.Controls.DataGridBoundColumn;
global using TColor = Avalonia.Media.Color;
global using TKeys = Avalonia.Input.Key;
global using TKeyModifiers = Avalonia.Input.KeyModifiers;
global using TIcon = Avalonia.Controls.WindowIcon;
global using TTreeNode = ProFak.UI.WezelMenu;
using Avalonia.Layout;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Interactivity;
using System.Globalization;

namespace ProFak.UI;

class Kontrolki
{
	public static TLabel Label(string tekst)
	{
		var label = new TLabel();
		label.HorizontalContentAlignment = HorizontalAlignment.Right;
		label.VerticalContentAlignment = VerticalAlignment.Center;
		label.Padding = new TPadding(3, 3);
		label.Content = tekst;
		return label;
	}

	public static TLinkLabel Link(string tekst, Action? akcja = null, bool wysrodkowany = false)
	{
		var link = new TLinkLabel();
		link.Content = tekst;
		link.HorizontalAlignment = wysrodkowany ? HorizontalAlignment.Center : HorizontalAlignment.Left;
		if (akcja != null) link.Click += BezpiecznaAkcja(akcja).Invoke;
		return link;
	}

	public static TText Text(string tekst, bool pogrubiony = false, int rozmiar = 9, bool wysrodkowany = false)
	{
		var text = new TText();
		text.HorizontalAlignment = wysrodkowany ? HorizontalAlignment.Center : HorizontalAlignment.Left;
		text.VerticalAlignment = VerticalAlignment.Center;
		text.Text = tekst;
		text.FontSize = rozmiar * 12 / 9;
		text.FontWeight = pogrubiony ? FontWeight.Bold : FontWeight.Regular;
		text.TextWrapping = TextWrapping.WrapWithOverflow;
		return text;
	}

	public static HyperlinkButton LinkPomoc(string tresc)
	{
		void Pomoc() => OknoKomunikatu.Informacja(tresc);
		return Link("[?]", Pomoc);
	}

	public static TButton Button(string tekst, Action? akcja = null)
	{
		var button = new TButton();
		button.Margin = new TPadding(3, 3);
		button.Padding = new TPadding(7, 3);
		button.Text = Wyglad.IkonyAkcji ? tekst : Wyglad.NazwaBezIkony(tekst);
		if (akcja != null) button.Click += BezpiecznaAkcja(akcja);
		return button;
	}

	public static TButton ButtonSlownik(Action? akcja = null)
	{
		var button = Button("...", akcja: akcja);
		button.Width = 25;
		button.Height = 25;
		return button;
	}

	public static TButton ButtonDodaj(Action akcja)
	{
		var button = Button(Wyglad.IkonyAkcji ? "➕" : "+", akcja: akcja);
		button.Width = 25;
		button.Height = 25;
		return button;
	}

	public static TButton ButtonMenu(string tekst, TMenuItem[] pozycje)
	{
		var menu = new TContextMenu();
		menu.ItemsSource = pozycje;
		var button = new DropDownButton();
		button.Content = tekst;
		button.ContextMenu = menu;
		button.Click += delegate { button.ContextMenu.Open(); };
		return button;
	}

	private static EventHandler<RoutedEventArgs> BezpiecznaAkcja(Action akcja)
	{
		void Uruchom(object? sender, EventArgs e)
		{
			try
			{
				akcja();
			}
			catch (Exception exc)
			{
				OknoBledu.Pokaz(exc);
			}
		}

		return Uruchom;
	}

	public static TTextBox TextBox(bool haslo = false, string? podpowiedz = null, int szerokosc = 200, Action? zmienionaWartosc = null)
	{
		var textBox = new TTextBox();
		textBox.MinWidth = szerokosc;
		textBox.Margin = new TPadding(3, 3);
		textBox.VerticalAlignment = VerticalAlignment.Center;
		if (haslo) textBox.PasswordChar = '*';
		if (!String.IsNullOrEmpty(podpowiedz)) textBox.PlaceholderText = podpowiedz;
		if (zmienionaWartosc != null) textBox.TextChanged += BezpiecznaAkcja(zmienionaWartosc);
		return textBox;
	}

	public static TTextArea TextArea(int linie = -1, bool proporcjonalna = true, Action? zmienionaWartosc = null)
	{
		var textBox = new TTextArea();
		textBox.AcceptsReturn = true;
		textBox.MinLines = Math.Max(2, linie);
		textBox.TextWrapping = TextWrapping.Wrap;
		textBox.Margin = new TPadding(3, 3);
		if (!proporcjonalna) textBox.FontFamily = new Avalonia.Media.FontFamily("Consolas");
		if (zmienionaWartosc != null) textBox.TextChanged += BezpiecznaAkcja(zmienionaWartosc);
		return textBox;
	}

	public static TCheckBox CheckBox(string? etykieta = null, Action? zmienionaWartosc = null)
	{
		var checkBox = new TCheckBox();
		checkBox.Margin = new TPadding(3, 3);
		if (!String.IsNullOrEmpty(etykieta)) checkBox.Content = etykieta;
		if (zmienionaWartosc != null) checkBox.IsCheckedChanged += BezpiecznaAkcja(zmienionaWartosc);
		return checkBox;
	}

	public static TRadioButton RadioButton(string? etykieta = null)
	{
		var radioButton = new TRadioButton();
		radioButton.Margin = new TPadding(3, 3);
		if (!String.IsNullOrEmpty(etykieta)) radioButton.Content = new TText { Text = etykieta, TextWrapping = TextWrapping.Wrap };
		return radioButton;
	}

	/// <summary>
	/// Miejsce na przyciski zmiany wartości, doliczane do szerokości pola liczbowego, żeby
	/// szerokość podana przez wywołującego dotyczyła samego tekstu - tak samo w Avalonii i WinForms.
	/// </summary>
	public const int SzerokoscPrzyciskowNumericUpDown = 0; // 30;

	public static TNumericUpDown NumericUpDown(int poPrzecinku = 2, int szerokosc = 0, Action? zmienionaWartosc = null)
	{
		var numericUpDown = new TNumericUpDown();
		if (szerokosc == 0)
		{
			numericUpDown.MinWidth = 100 + SzerokoscPrzyciskowNumericUpDown;
		}
		else
		{
			numericUpDown.MinWidth = szerokosc + SzerokoscPrzyciskowNumericUpDown;
			numericUpDown.MaxWidth = szerokosc + SzerokoscPrzyciskowNumericUpDown;
		}
		numericUpDown.Margin = new TPadding(3, 3);
		numericUpDown.NumberFormat = new NumberFormatInfo { NumberDecimalDigits = poPrzecinku };
		numericUpDown.TextAlignment = TextAlignment.Right;
		numericUpDown.VerticalAlignment = VerticalAlignment.Center;
		numericUpDown.ShowButtonSpinner = false;
		numericUpDown.Padding = new TPadding(0, 0);
		numericUpDown.Minimum = -999999999;
		numericUpDown.Maximum = 999999999;
		if (zmienionaWartosc != null) numericUpDown.ValueChanged += BezpiecznaAkcja(zmienionaWartosc);
		return numericUpDown;
	}

	public static TDatePicker DatePicker(bool tylkoMiesiac = false, bool dopuscPusta = false, int szerokosc = 160)
	{
		var datePicker = new TDatePicker();
		datePicker.MinWidth = szerokosc;
		datePicker.Margin = new TPadding(3, 3);
		datePicker.VerticalAlignment = VerticalAlignment.Center;
		datePicker.SelectedDateFormat = CalendarDatePickerFormat.Custom;
		datePicker.CustomDateFormatString = tylkoMiesiac ? "MM-yyyy" : Wyglad.FormatDaty;
		return datePicker;
	}

	public static TComboBox DropDownList(int szerokosc = 0, Action? zmienionaWartosc = null)
	{
		var comboBox = new TComboBox();
		comboBox.Margin = new TPadding(3, 3);
		comboBox.IsEditable = false;
		comboBox.VerticalAlignment = VerticalAlignment.Center;
		if (szerokosc == 0)
		{
			comboBox.MinWidth = 50;
		}
		else
		{
			comboBox.MinWidth = szerokosc;
			comboBox.MaxWidth = szerokosc;
		}
		if (zmienionaWartosc != null) comboBox.SelectionChanged += BezpiecznaAkcja(zmienionaWartosc);
		return comboBox;
	}

	public static TSuggestBox SuggestBox(string[]? wartosci = null)
	{
		var autoCompleteBox = new AutoCompleteBox();
		autoCompleteBox.Margin = new TPadding(3, 3);
		autoCompleteBox.Width = 200;
		autoCompleteBox.FilterMode = AutoCompleteFilterMode.Contains;
		autoCompleteBox.VerticalAlignment = VerticalAlignment.Center;
		if (wartosci != null) autoCompleteBox.ItemsSource = wartosci;
		return autoCompleteBox;
	}

	public static TMenu Menu(TMenuItem[] pozycje, TControl? wyswietlDla = null)
	{
		var menu = new TMenu();
		menu.ItemsSource = pozycje;
		if (wyswietlDla != null) menu.Open(wyswietlDla);
		return menu;
	}

	public static TMenuItem MenuItem(string etykieta, Action akcja, string? skrot = null)
	{
		var pozycja = new TMenuItem();
		pozycja.Header = etykieta;
		if (!String.IsNullOrEmpty(skrot)) pozycja.InputGesture = Avalonia.Input.KeyGesture.Parse(skrot.Replace("-", "+").Replace("INS", "INSERT").Replace("DEL", "DELETE"));
		pozycja.Click += BezpiecznaAkcja(akcja);
		return pozycja;
	}

	public static TListBox ListBox(Action? zmienionaWartosc = null, object[]? wartosci = null)
	{
		var listBox = new TListBox();
		if (wartosci != null) foreach (var wartosc in wartosci) listBox.Items.Add(wartosc);
		if (zmienionaWartosc != null) listBox.SelectionChanged += BezpiecznaAkcja(zmienionaWartosc);
		return listBox;
	}

	public static TProgressBar ProgressBar()
	{
		var progressBar = new TProgressBar();
		progressBar.IsIndeterminate = true;
		progressBar.Width = 250;
		return progressBar;
	}

	public static TColor Color(int r, int g, int b) => new TColor(255, (byte)r, (byte)g, (byte)b);
}

static class RozszerzeniaKontrolek
{
	extension(TControl kontrolka)
	{
		public bool Enabled { get => kontrolka.IsEnabled; set => kontrolka.IsEnabled = value; }
		public bool Visible { get => kontrolka.IsVisible; set => kontrolka.IsVisible = value; }
	}

	extension(TButton kontrolka)
	{
		public string Text { get => kontrolka.Content is string text ? text : ""; set => kontrolka.Content = value.Replace("_", "__"); }
	}

	extension(TLabel kontrolka)
	{
		public string Text { get => kontrolka.Content is string text ? text : ""; set => kontrolka.Content = value; }
	}

	extension(TTextBox kontrolka)
	{
		public bool ReadOnly { get => kontrolka.IsReadOnly; set => kontrolka.IsReadOnly = value; }
	}

	extension(TNumericUpDown kontrolka)
	{
		public int DecimalPlaces { get => kontrolka.NumberFormat?.NumberDecimalDigits ?? 0; set => kontrolka.NumberFormat = new NumberFormatInfo { NumberDecimalDigits = value }; }
	}

	extension(TDatePicker kontrolka)
	{
		public DateTime Value { get => kontrolka.SelectedDate ?? default; set => kontrolka.SelectedDate = value; }
	}

	extension(TCheckBox kontrolka)
	{
		public bool Checked { get => kontrolka.IsChecked ?? false; set => kontrolka.IsChecked = value; }
	}

	extension(TRadioButton kontrolka)
	{
		public bool Checked { get => kontrolka.IsChecked ?? false; set => kontrolka.IsChecked = value; }
	}

	extension(TLinkLabel kontrolka)
	{
		public string Text { get => kontrolka.Content is string text ? text : ""; set => kontrolka.Content = value; }
	}

	extension(TSuggestBox kontrolka)
	{
		public object? SelectedValue { get => (kontrolka?.SelectedItem as IPozycjaListy)?.Wartosc; set => kontrolka.SelectedItem = kontrolka.ItemsSource?.OfType<IPozycjaListy>().FirstOrDefault(e => e.CzyPasuje(value)); }
	}

	extension(TComboBox kontrolka)
	{
		public object? DataSource { get => kontrolka.ItemsSource; set => kontrolka.ItemsSource = (System.Collections.IEnumerable?)value; }
		public void BeginUpdate() { }
		public void EndUpdate() { }
	}

	extension(TDataGrid kontrolka)
	{
		public object? DataSource { get => kontrolka.ItemsSource; set => kontrolka.ItemsSource = (System.Collections.IEnumerable?)value; }
	}

	extension(TDataGridColumn kontrolka)
	{
		public bool Visible { get => kontrolka.IsVisible; set => kontrolka.IsVisible = value; }
		public string Name => kontrolka.SortMemberPath;
	}
}
#endif