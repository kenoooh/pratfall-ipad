using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerGoldAttractorComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Area3D Trigger;

	[Export(PropertyHint.None, "")]
	public Node3D AttractTarget;

	[Export(PropertyHint.None, "")]
	public double SpawnAttractDelay = 1.0;

	[Export(PropertyHint.None, "")]
	public float AttractForce = 150f;

	[Export(PropertyHint.None, "")]
	public float CollectDistance = 0.5f;

	[Export(PropertyHint.None, "")]
	public AudioClip CollectSound;

	[Export(PropertyHint.None, "")]
	public AudioClip Collect5GSound;

	private List<RigidBody3DCheapEntity> _coinsToAttract = new List<RigidBody3DCheapEntity>();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnEnterTree()
	{
		Trigger.BodyEntered += OnBodyEntered;
		Trigger.BodyExited += OnBodyExited;
	}

	public void OnExitTree()
	{
		Trigger.BodyEntered -= OnBodyEntered;
		Trigger.BodyExited -= OnBodyExited;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is RigidBody3DCheapEntity entity && entity.GoldCoinComponent.IsValid())
		{
			_coinsToAttract.Add(entity);
		}
	}

	private void OnBodyExited(Node3D body)
	{
		if (body is RigidBody3DCheapEntity entity && entity.GoldCoinComponent.IsValid())
		{
			_coinsToAttract.Remove(entity);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		double time = Time.GetTicksMsec();
		for (int i = 0; i < _coinsToAttract.Count; i++)
		{
			RigidBody3DCheapEntity coin = _coinsToAttract[i];
			if (!coin.IsValid())
			{
				_coinsToAttract.RemoveAt(i--);
			}
			else
			{
				if (!(time - coin.GoldCoinComponent.SpawnTime > SpawnAttractDelay * 1000.0))
				{
					continue;
				}
				Vector3 dir = AttractTarget.GlobalPosition - coin.GlobalPosition;
				if (dir.Length() < CollectDistance)
				{
					if (coin.GoldCoinComponent.Value > 1)
					{
						Collect5GSound.Play(AttractTarget.GlobalPosition);
					}
					else
					{
						CollectSound.Play(AttractTarget.GlobalPosition);
					}
					_coinsToAttract.RemoveAt(i--);
					GoldManager.Instance.CollectGoldCoin(coin);
				}
				else
				{
					dir = dir.Normalized();
					coin.GravityScale = 0f;
					coin.ApplyCentralForce(dir * AttractForce);
				}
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
		return ComponentType.PlayerGoldAttractorComponent;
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
