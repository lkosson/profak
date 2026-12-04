#if AVALONIA

namespace ProFak.UI;

class Grupa : Avalonia.Controls.GroupBox
{
	protected override Type StyleKeyOverride => typeof(Avalonia.Controls.GroupBox);

	public Grupa(string opis, TControl zawartosc)
	{
		Header = opis;
		Content = zawartosc;
		Margin = new TPadding(3, 3);
		CornerRadius = new Avalonia.CornerRadius(0);
	}
}
#endif