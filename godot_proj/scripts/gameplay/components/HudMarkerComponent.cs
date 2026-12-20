using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class HudMarkerComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Control Control;

	[Export(PropertyHint.None, "")]
	public bool Enabled = true;

	[Export(PropertyHint.None, "")]
	public bool ShowOffScreenAtBorder = true;

	[Export(PropertyHint.None, "")]
	public float MaxDistance = -1f;

	[Export(PropertyHint.None, "")]
	public float MinDistance = -1f;

	[Export(PropertyHint.None, "")]
	public bool ShowDistance;

	[Export(PropertyHint.None, "")]
	public Control DistanceLabelBox;

	[Export(PropertyHint.None, "")]
	public Label DistanceLabel;

	[Export(PropertyHint.None, "")]
	public float MinDistanceToShowLabel = 100f;

	private int _lastDistance = -1;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		NodeInstanceRegistry.Instance.RegisterNode(this);
	}

	public void OnDestroy()
	{
		NodeInstanceRegistry.Instance.UnregisterNode(this);
	}

	public override void _Process(double delta)
	{
		if (!ShowDistance || !Enabled || !Control.Visible || !Player.LocalPlayer.IsValid())
		{
			return;
		}
		float distance = GetEntity<Node3D>().GlobalPosition.DistanceTo(Player.LocalPlayer.GlobalPosition);
		if (distance > MinDistanceToShowLabel)
		{
			DistanceLabelBox.Visible = false;
			return;
		}
		DistanceLabelBox.Visible = true;
		int roundedDistance = Helper.ConvertMetersToUserUnits(distance);
		if (roundedDistance != _lastDistance)
		{
			_lastDistance = roundedDistance;
			if (SettingsManager.Current.General.UseMetricUnits)
			{
				DistanceLabel.Text = $"{roundedDistance}m";
			}
			else
			{
				DistanceLabel.Text = $"{roundedDistance}ft";
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.HudMarkerComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
