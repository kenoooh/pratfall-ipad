using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class FlareBarUIController : Node, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Control ProgressBar;

	[Export(PropertyHint.None, "")]
	public Control Flare1;

	[Export(PropertyHint.None, "")]
	public Control Flare2;

	[Export(PropertyHint.None, "")]
	public Control Flare3;

	private Color _initialFlareColor;

	public void OnStart()
	{
		_initialFlareColor = Flare1.SelfModulate;
	}

	public override void _Process(double delta)
	{
		if (Player.LocalPlayer.IsValid())
		{
			ThrowFlareComponent throwFlareComponent = Player.LocalPlayer.ThrowFlareComponent;
			Flare1.SelfModulate = ((throwFlareComponent.CurrentFlares >= 1) ? _initialFlareColor : Colors.Transparent);
			Flare2.SelfModulate = ((throwFlareComponent.CurrentFlares >= 2) ? _initialFlareColor : Colors.Transparent);
			Flare3.SelfModulate = ((throwFlareComponent.CurrentFlares >= 3) ? _initialFlareColor : Colors.Transparent);
			float totalTime = throwFlareComponent.FlareRecoverySeconds * (float)throwFlareComponent.CurrentFlares + throwFlareComponent.CurrentFlareRecoveryTime;
			ProgressBar.CustomMinimumSize = new Vector2(48f, totalTime / (throwFlareComponent.FlareRecoverySeconds * (float)throwFlareComponent.MaxFlares) * 156f);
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
