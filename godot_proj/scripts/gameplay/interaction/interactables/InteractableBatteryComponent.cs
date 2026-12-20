using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableBatteryComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public int Duration = 60;

	[Export(PropertyHint.None, "")]
	public bool Toggleable;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToDisable;

	[Export(PropertyHint.None, "")]
	public AudioClip TurnOffSound;

	[Export(PropertyHint.None, "")]
	public AudioClip ToggleSound;

	private NetworkVarInt _currentDuration = new NetworkVarInt();

	private NetworkVarBool _isOn = new NetworkVarBool();

	private float _localTime;

	private bool _wasTurnedOff;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentDuration);
		Entity.NetworkComponent.RegisterVar(_isOn);
		_isOn.OnValueChanged += delegate(bool b)
		{
			Node3D[] nodesToDisable = NodesToDisable;
			for (int i = 0; i < nodesToDisable.Length; i++)
			{
				nodesToDisable[i].Visible = b;
			}
			Node3D entity = GetEntity<Node3D>();
			ToggleSound.Play(entity.GlobalPosition);
		};
		_currentDuration.OnValueChanged += delegate(int i)
		{
			if (!_wasTurnedOff && i >= Duration)
			{
				_wasTurnedOff = true;
				TurnOff();
			}
		};
	}

	public void OnStart()
	{
		if (!Toggleable)
		{
			return;
		}
		InteractableComponent interactable = Interactable;
		interactable.OnPrimaryAction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnPrimaryAction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (Entity.NetworkComponent.HasAuthority() && _currentDuration.Value < Duration)
			{
				_isOn.Value = !_isOn.Value;
			}
		});
	}

	private void TurnOff()
	{
		Node3D[] nodesToDisable = NodesToDisable;
		for (int i = 0; i < nodesToDisable.Length; i++)
		{
			nodesToDisable[i].Visible = false;
		}
		Node3D root = GetEntity<Node3D>();
		TurnOffSound.Play(root.GlobalPosition);
	}

	public override void _Process(double delta)
	{
		if (Entity.NetworkComponent.HasAuthority() && GetEntity<Node3D>().Visible && (!Toggleable || _isOn.Value) && _currentDuration.Value < Duration)
		{
			_localTime += (float)delta;
			if (_localTime >= 1f)
			{
				_localTime--;
				_currentDuration.Value++;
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
		return ComponentType.InteractableBatteryComponent;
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
