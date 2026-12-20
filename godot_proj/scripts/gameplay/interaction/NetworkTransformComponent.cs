#define INCLUDE_LOGGING
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class NetworkTransformComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public bool EnabledInitially = true;

	[Export(PropertyHint.None, "")]
	public bool LocalTransform;

	[Export(PropertyHint.None, "")]
	public bool SyncVelocities = true;

	[Export(PropertyHint.None, "")]
	public bool IsStatic;

	private readonly NetworkVarVector3 _position = new NetworkVarVector3();

	private readonly NetworkVarVector3 _rotation = new NetworkVarVector3();

	private readonly NetworkVarVector3 _linearVelocity = new NetworkVarVector3();

	private readonly NetworkVarVector3 _angularVelocity = new NetworkVarVector3();

	private readonly NetworkVarBool _enabled = new NetworkVarBool(value: true);

	private readonly NetworkVarBool _frozen = new NetworkVarBool(value: true);

	private readonly NetworkVarVector3 _restPosition = new NetworkVarVector3();

	private readonly NetworkVarVector3 _restRotation = new NetworkVarVector3();

	private const ulong RestSendDelayMs = 500uL;

	private const float RestPositionEpsilon = 0.001f;

	private const float RestRotationEpsilon = 0.001f;

	private Vector3 _stillPosition;

	private Vector3 _stillRotation;

	private ulong _stillSinceMs;

	private bool _hasStillTransform;

	private bool _restSent;

	private readonly NetworkVarVector3 _startPosition = new NetworkVarVector3();

	private readonly NetworkVarVector3 _startRotation = new NetworkVarVector3();

	private bool _receivedRemoteTransform;

	private bool _hadUpdate;

	private const float MinLinearVelocity = 0.05f;

	private const float MinAngularVelocity = 0.05f;

	private IEntity __internalEntity;

	public bool Enabled
	{
		get
		{
			return _enabled.Value;
		}
		set
		{
			if (Entity.NetworkComponent.HasAuthority())
			{
				_enabled.Value = value;
			}
		}
	}

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		base._Ready();
		NetworkMessageSendOption motionSendOption = (IsStatic ? NetworkMessageSendOption.Reliable : NetworkMessageSendOption.Unreliable);
		Entity.NetworkComponent.RegisterVar(_enabled);
		Entity.NetworkComponent.RegisterVar(_position, motionSendOption);
		Entity.NetworkComponent.RegisterVar(_rotation, motionSendOption);
		Entity.NetworkComponent.RegisterVar(_linearVelocity, motionSendOption);
		Entity.NetworkComponent.RegisterVar(_angularVelocity, motionSendOption);
		Entity.NetworkComponent.RegisterVar(_frozen);
		Entity.NetworkComponent.RegisterVar(_restPosition);
		Entity.NetworkComponent.RegisterVar(_restRotation);
		Entity.NetworkComponent.RegisterVar(_startPosition);
		Entity.NetworkComponent.RegisterVar(_startRotation);
		NetworkComponent networkComponent = Entity.NetworkComponent;
		networkComponent.OnAuthorityChanged = (NetworkComponent.AuthorityChangedCallback)Delegate.Combine(networkComponent.OnAuthorityChanged, (NetworkComponent.AuthorityChangedCallback)delegate
		{
			SetPhysicsProcess(enable: true);
		});
		_position.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			_receivedRemoteTransform = true;
			if (Enabled)
			{
				Node3D entity = GetEntity<Node3D>();
				if (entity.IsValid())
				{
					if (!newValue.IsFinite())
					{
						Log.Error($"Invalid position:\n{newValue} ({GetPath()})", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\interaction\\NetworkTransformComponent.cs", 88);
					}
					else if (LocalTransform)
					{
						entity.Position = newValue;
					}
					else if (entity.GlobalPosition.DistanceSquaredTo(newValue) > 0.010000001f)
					{
						entity.GlobalPosition = newValue;
					}
				}
			}
		};
		_rotation.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				Node3D entity = GetEntity<Node3D>();
				if (entity.IsValid())
				{
					if (LocalTransform)
					{
						entity.Rotation = newValue;
					}
					else
					{
						entity.GlobalRotation = newValue;
					}
				}
			}
		};
		_linearVelocity.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (entity.IsValid())
				{
					entity.LinearVelocity = newValue;
				}
			}
		};
		_angularVelocity.OnRemoteValueChanged += delegate(Vector3 newValue)
		{
			if (Enabled)
			{
				RigidBody3D entity = GetEntity<RigidBody3D>();
				if (entity.IsValid())
				{
					entity.AngularVelocity = newValue;
				}
			}
		};
		_frozen.OnRemoteValueChanged += delegate(bool newValue)
		{
			RigidBody3D entity = GetEntity<RigidBody3D>();
			if (entity.IsValid())
			{
				entity.Freeze = newValue;
			}
		};
		_startPosition.OnRemoteValueChanged += delegate
		{
			ApplyStartTransform();
		};
		_startRotation.OnRemoteValueChanged += delegate
		{
			ApplyStartTransform();
		};
		_restPosition.OnRemoteValueChanged += delegate
		{
			ApplyRestTransform();
		};
		_restRotation.OnRemoteValueChanged += delegate
		{
			ApplyRestTransform();
		};
	}

	public void OnStart()
	{
		UpdateNetVariables();
		if (Entity.NetworkComponent.HasAuthority())
		{
			_enabled.Value = EnabledInitially;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				ApplyTransform();
			}
		}, 1uL);
	}

	[DebugAction("Debug")]
	private void LogNetworkTransformComponents()
	{
		List<NetworkComponent> networkComponents = Network.ComponentManager.GetNetworkComponents();
		Dictionary<string, int> counts = new Dictionary<string, int>();
		int totalVars = 0;
		foreach (NetworkComponent networkComponent in networkComponents)
		{
			string path = networkComponent.GetEntity<Node>().SceneFilePath;
			if (counts.TryGetValue(path, out var count))
			{
				counts[path] = count + 1;
			}
			else
			{
				counts.Add(path, 1);
			}
			totalVars += networkComponent.Vars.Count;
		}
		foreach (KeyValuePair<string, int> item in counts)
		{
			item.Deconstruct(out var _, out var _);
		}
	}

	public void ApplyTransform()
	{
		if (!Enabled || Entity.NetworkComponent.HasAuthority())
		{
			return;
		}
		if (!_receivedRemoteTransform && !IsStatic)
		{
			ApplyStartTransform();
			if (Entity is RigidBody3D body)
			{
				body.Freeze = _frozen.Value;
			}
			return;
		}
		if (!_position.Value.IsFinite())
		{
			Log.Error($"Invalid position:\n{_position.Value} ({GetPath()})", null, "C:\\Dev\\pratfall\\Project\\scripts\\gameplay\\interaction\\NetworkTransformComponent.cs", 213);
			return;
		}
		if (LocalTransform)
		{
			GetEntity<Node3D>().Position = _position.Value;
			GetEntity<Node3D>().Rotation = _rotation.Value;
		}
		else
		{
			GetEntity<Node3D>().GlobalPosition = _position.Value;
			GetEntity<Node3D>().GlobalRotation = _rotation.Value;
		}
		if (Entity is RigidBody3D rigidBody)
		{
			rigidBody.Freeze = _frozen.Value;
		}
	}

	private void UpdateNetVariables()
	{
		if (!Enabled)
		{
			return;
		}
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (networkComponent.IsValid() && networkComponent.HasAuthority())
		{
			Node3D node3D = GetEntity<Node3D>();
			Vector3 position = (LocalTransform ? node3D.Position : node3D.GlobalPosition);
			Vector3 rotation = (LocalTransform ? node3D.Rotation : node3D.GlobalRotation);
			_position.Value = position;
			_rotation.Value = rotation;
			if (!IsStatic)
			{
				UpdateRestTransform(position, rotation);
			}
			if (SyncVelocities && Entity is RigidBody3D rBody)
			{
				_linearVelocity.Value = RestingAsZero(rBody.LinearVelocity, rBody.Sleeping, 0.05f);
				_angularVelocity.Value = RestingAsZero(rBody.AngularVelocity, rBody.Sleeping, 0.05f);
			}
			if (Entity is RigidBody3D rbody)
			{
				_frozen.Value = rbody.Freeze;
			}
			_hadUpdate = true;
		}
	}

	private void UpdateRestTransform(Vector3 position, Vector3 rotation)
	{
		ulong now = Time.GetTicksMsec();
		bool first = !_hasStillTransform;
		if (first || position.DistanceSquaredTo(_stillPosition) > 1.0000001E-06f || (rotation - _stillRotation).LengthSquared() > 1.0000001E-06f)
		{
			_stillPosition = position;
			_stillRotation = rotation;
			_stillSinceMs = now;
			_hasStillTransform = true;
			_restSent = false;
			if (first && !_receivedRemoteTransform)
			{
				_startPosition.Value = position;
				_startRotation.Value = rotation;
			}
		}
		else if (!_restSent && now - _stillSinceMs >= 500)
		{
			_restSent = true;
			_restPosition.Value = position;
			_restRotation.Value = rotation;
		}
	}

	private void ApplyStartTransform()
	{
		if (!Enabled || IsStatic || _receivedRemoteTransform)
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		if (!entity.IsValid())
		{
			return;
		}
		Vector3 position = _startPosition.Value;
		Vector3 rotation = _startRotation.Value;
		if ((!(position == Vector3.Zero) || !(rotation == Vector3.Zero)) && position.IsFinite() && rotation.IsFinite())
		{
			if (LocalTransform)
			{
				entity.Position = position;
				entity.Rotation = rotation;
			}
			else
			{
				entity.GlobalPosition = position;
				entity.GlobalRotation = rotation;
			}
		}
	}

	private void ApplyRestTransform()
	{
		if (!Enabled || IsStatic)
		{
			return;
		}
		Node3D entity = GetEntity<Node3D>();
		if (!entity.IsValid())
		{
			return;
		}
		Vector3 position = _restPosition.Value;
		Vector3 rotation = _restRotation.Value;
		if ((!(position == Vector3.Zero) || !(rotation == Vector3.Zero)) && position.IsFinite() && rotation.IsFinite())
		{
			_receivedRemoteTransform = true;
			if (LocalTransform)
			{
				entity.Position = position;
				entity.Rotation = rotation;
			}
			else
			{
				entity.GlobalPosition = position;
				entity.GlobalRotation = rotation;
			}
			if (entity is RigidBody3D { Freeze: false } rigidBody)
			{
				rigidBody.LinearVelocity = Vector3.Zero;
				rigidBody.AngularVelocity = Vector3.Zero;
			}
		}
	}

	private static Vector3 RestingAsZero(Vector3 velocity, bool sleeping, float min)
	{
		if (!sleeping && !(velocity.LengthSquared() < min * min))
		{
			return velocity;
		}
		return Vector3.Zero;
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		NetworkComponent networkComponent = Entity.NetworkComponent;
		if (!networkComponent.IsValid() || !networkComponent.HasAuthority())
		{
			SetPhysicsProcess(enable: false);
		}
		else if (IsStatic && _hadUpdate)
		{
			SetPhysicsProcess(enable: false);
		}
		else
		{
			UpdateNetVariables();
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
		return ComponentType.NetworkTransformComponent;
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
