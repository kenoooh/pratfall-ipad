using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class TalkAnimationBlendComponent : Node, IComponent
{
	private static readonly StringName BlendAmountParam = new StringName("parameters/talk/blend_position");

	[Export(PropertyHint.None, "")]
	public AnimationTree TargetTree;

	[Export(PropertyHint.None, "")]
	public AnimationTree SpectatorTargetTree;

	[Export(PropertyHint.None, "")]
	public float RandomIntensity = 0.7f;

	[Export(PropertyHint.None, "")]
	public float LerpSpeed = 30f;

	[Export(PropertyHint.None, "")]
	public float MinVolume = 0.1f;

	[Export(PropertyHint.None, "")]
	public float RandomizeInterval = 0.05f;

	[Export(PropertyHint.None, "")]
	public Vector2 DelayRange = new Vector2(0f, 0.05f);

	public bool ShowMouthOpenABit;

	private float _currentTarget;

	private float _currentBlend;

	private float _time;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Process(double delta)
	{
		base._Process(delta);
		_time += (float)delta;
		if (_time > RandomizeInterval)
		{
			_time -= RandomizeInterval;
			_currentTarget = (float)GD.RandRange(-1.0, 1.0) * RandomIntensity;
			_time -= (float)GD.RandRange(DelayRange.X, DelayRange.Y);
		}
		float target = Entity.NetworkVoicePlayerComponent.NormalizedVoiceLevel;
		if (target > MinVolume)
		{
			target += _currentTarget;
		}
		target = Mathf.Clamp(target, 0f, 1f);
		_currentBlend = Mathf.Lerp(_currentBlend, target, (float)delta * LerpSpeed);
		if (ShowMouthOpenABit)
		{
			target = Mathf.Max(0.3f, target);
		}
		TargetTree.Set(BlendAmountParam, Mathf.Remap(target, 0f, 1f, -1f, 1f));
		SpectatorTargetTree.Set(BlendAmountParam, Mathf.Remap(target, 0f, 1f, -1f, 1f));
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.TalkAnimationBlendComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
