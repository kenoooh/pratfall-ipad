using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class TrackerHatNumberComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Label3D Label;

	[Export(PropertyHint.None, "")]
	public StatsConfig TargetStats;

	[Export(PropertyHint.None, "")]
	public Color[] TextColors;

	private StatsRuntimeBehavior _statsRuntimeBehavior;

	private float _timer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		UpdateNumber();
	}

	public override void _Process(double delta)
	{
		_timer += (float)delta;
		if (_timer > 1f)
		{
			_timer--;
			UpdateNumber();
		}
	}

	private void UpdateNumber()
	{
		if (!_statsRuntimeBehavior.IsValid())
		{
			_statsRuntimeBehavior = Entity.StatsRuntimeComponent.GetStatsRuntimeBehavior(TargetStats);
		}
		if (_statsRuntimeBehavior.IsValid())
		{
			_statsRuntimeBehavior.GetProgress(out var progress, out var _);
			int number = (int)progress % 1000;
			int colorIndex = (int)progress / 1000;
			Color color = TextColors[colorIndex % TextColors.Length];
			Label.Text = $"{number:000}";
			Label.Modulate = color;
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
		return ComponentType.TrackerHatNumberComponent;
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
