using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class WaterAudioManager : Node, ILifecycleHandler
{
	public static WaterAudioManager Instance;

	[Export(PropertyHint.None, "")]
	public int GameBusIndex = 1;

	[Export(PropertyHint.None, "")]
	public int WaterEffectBusIndex = 1;

	private List<Node3D> _waterBubbles = new List<Node3D>();

	public void OnReady()
	{
		Instance = this;
	}

	public void OnStart()
	{
		UpdateWaterAudioEffect();
	}

	public void OnDestroy()
	{
		UpdateWaterAudioEffect();
	}

	public void RegisterWaterArea(Node3D waterArea)
	{
		if (!_waterBubbles.Contains(waterArea))
		{
			_waterBubbles.Add(waterArea);
		}
		UpdateWaterAudioEffect();
	}

	public void UnregisterWaterArea(Node3D waterArea)
	{
		_waterBubbles.Remove(waterArea);
		UpdateWaterAudioEffect();
	}

	private void UpdateWaterAudioEffect()
	{
		for (int i = 0; i < _waterBubbles.Count; i++)
		{
			if (!_waterBubbles[i].IsValid())
			{
				_waterBubbles.RemoveAt(i--);
			}
		}
		AudioServer.SetBusEffectEnabled(GameBusIndex, WaterEffectBusIndex, _waterBubbles.Count > 0);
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
