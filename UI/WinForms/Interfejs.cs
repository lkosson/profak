#if WINFORMS
namespace ProFak.UI;

class Interfejs
{
	private static bool interfejsGotowy;

	public static void Przygotuj()
	{
		if (interfejsGotowy) return;
		interfejsGotowy = true;
		Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		using var form = new Form();
		form.Handle.ToString();
	}
}
#endif
