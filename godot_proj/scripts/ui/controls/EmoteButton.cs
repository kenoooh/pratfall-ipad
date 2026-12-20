using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class EmoteButton : Control, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public TextureRect TextureRect;

	[Export(PropertyHint.None, "")]
	public Color NormalColor = Colors.White;

	[Export(PropertyHint.None, "")]
	public Color DisabledColor = Colors.Gray;

	[Export(PropertyHint.None, "")]
	public Color HoveredColor = Colors.DarkGray;

	[Export(PropertyHint.None, "")]
	public Label Title;

	[Export(PropertyHint.None, "")]
	public bool IsEnabled = true;

	[Export(PropertyHint.None, "")]
	public AnimationStateEmoteType EmoteType;

	public void OnStart()
	{
		Title.RotationDegrees = 0f - base.RotationDegrees;
		TextureRect.SelfModulate = (IsEnabled ? NormalColor : DisabledColor);
	}

	public void SetHovered(bool hovered)
	{
		if (IsEnabled)
		{
			TextureRect.SelfModulate = (hovered ? HoveredColor : NormalColor);
		}
	}

	public void TriggerPressed()
	{
		if (Player.LocalPlayer.IsValid() && Player.LocalPlayer.PlayerEmoteComponent.IsValid())
		{
			Player.LocalPlayer.PlayerEmoteComponent.PlayEmote(EmoteType);
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
