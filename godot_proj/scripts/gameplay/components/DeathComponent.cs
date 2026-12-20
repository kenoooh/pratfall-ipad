using System;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class DeathComponent : Node, IComponent
{
	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool CanDie = true;

	[Export(PropertyHint.None, "")]
	public bool CanResurrect = true;

	[Export(PropertyHint.None, "")]
	public bool IsNetworked = true;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathClip;

	public Action OnDeath;

	public Action OnResurrect;

	private readonly NetworkVarBool _isDead = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _EnterTree()
	{
		RegisterComponent();
	}

	public override void _Ready()
	{
		if (IsNetworked)
		{
			Entity.NetworkComponent.RegisterVar(_isDead);
		}
		else
		{
			_isDead.EmitNetworkComponentError = false;
		}
		_isDead.OnValueChanged += delegate(bool newValue)
		{
			if (newValue)
			{
				Node3D entity = GetEntity<Node3D>();
				DeathClip.Play(entity.GlobalPosition);
				OnDeath?.Invoke();
			}
			else
			{
				OnResurrect?.Invoke();
			}
		};
	}

	private void OnMissionStart()
	{
		if (IsDead() && (!IsNetworked || Entity.NetworkComponent.HasAuthority()))
		{
			Resurrect();
		}
	}

	private void OnMissionEnd(bool obj)
	{
		if (IsDead() && (!IsNetworked || Entity.NetworkComponent.HasAuthority()))
		{
			Resurrect();
		}
	}

	public void Kill()
	{
		if (!_isDead.Value && CanDie)
		{
			_isDead.Value = true;
		}
	}

	public void Resurrect()
	{
		if (_isDead.Value && CanResurrect)
		{
			_isDead.Value = false;
		}
	}

	public bool IsDead()
	{
		return _isDead.Value;
	}

	public T GetEntity<T>() where T : class
	{
		return EcsHelper.CastEntityTo<T>(Entity);
	}

	public ComponentType GetComponentType()
	{
		return ComponentType.DeathComponent;
	}

	public void RegisterComponent()
	{
		EcsHelper.RegisterComponent(this);
	}
}
