using System;
using Godot;

[GlobalClass]
public partial class SpeedrunUIController : Control
{
	public static SpeedrunUIController Instance;

	[Export(PropertyHint.None, "")]
	public Control Root;

	[Export(PropertyHint.None, "")]
	public Label Text;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		Show(show: false);
	}

	public void Show(bool show)
	{
		Root.Visible = show;
	}

	public void SetTime(ulong ms)
	{
		Text.Text = FormatHhMmSsFff(ms);
	}

	public static string FormatHhMmSsFff(ulong totalMs)
	{
		int ms = (int)(totalMs % 1000);
		ulong num = totalMs / 1000;
		int s = (int)(num % 60);
		ulong num2 = num / 60;
		int m = (int)(num2 % 60);
		int h = (int)(num2 / 60 % 100);
		return string.Create(12, (h, m, s, ms), delegate(Span<char> span, (int h, int m, int s, int ms) v)
		{
			span[0] = (char)(48 + v.h / 10);
			span[1] = (char)(48 + v.h % 10);
			span[2] = ':';
			span[3] = (char)(48 + v.m / 10);
			span[4] = (char)(48 + v.m % 10);
			span[5] = ':';
			span[6] = (char)(48 + v.s / 10);
			span[7] = (char)(48 + v.s % 10);
			span[8] = '.';
			span[9] = (char)(48 + v.ms / 100);
			span[10] = (char)(48 + v.ms / 10 % 10);
			span[11] = (char)(48 + v.ms % 10);
		});
	}
}
