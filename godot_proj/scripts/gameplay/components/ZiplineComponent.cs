using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class ZiplineComponent : Node3D, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D RopeSlack;

	[Export(PropertyHint.None, "")]
	public Node3D RopeStraight;

	[Export(PropertyHint.None, "")]
	public Node3D StartPole;

	[Export(PropertyHint.None, "")]
	public Node3D Projectile;

	[Export(PropertyHint.None, "")]
	public GpuParticles3D HitParticles;

	[Export(PropertyHint.None, "")]
	public float ShootAnimationDuration = 1f;

	[Export(PropertyHint.None, "")]
	public Curve ShootCurve;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer3D FlyingAudioPlayer;

	[Export(PropertyHint.None, "")]
	public AudioClip ImpactSound;

	public NetworkVarVector3 StartPosition = new NetworkVarVector3();

	public NetworkVarVector3 EndPosition = new NetworkVarVector3();

	public NetworkVarBool IsEnabled = new NetworkVarBool();

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(StartPosition);
		Entity.NetworkComponent.RegisterVar(EndPosition);
		Entity.NetworkComponent.RegisterVar(IsEnabled);
	}

	public void OnStart()
	{
		Node3D entity = GetEntity<Node3D>();
		entity.GlobalPosition = (StartPosition.Value + EndPosition.Value) / 2f;
		entity.LookAtSafe(EndPosition.Value, Vector3.Up);
		Entity.LineComponent.StartPosition.Value = StartPosition.Value;
		Entity.LineComponent.EndPosition.Value = EndPosition.Value;
		Projectile.GlobalPosition = StartPosition.Value;
		StartPole.GlobalPosition = StartPosition.Value;
		InteractableComponent interactable = Interactable;
		interactable.IsVisibleAsInteractionCondition = (Func<InteractionComponent, InteractableComponent, bool>)Delegate.Combine(interactable.IsVisibleAsInteractionCondition, (Func<InteractionComponent, InteractableComponent, bool>)((InteractionComponent component, InteractableComponent interactableComponent) => IsEnabled.Value && component.Entity.ZiplineUserComponent.CurrentZipline != this));
		InteractableComponent interactable2 = Interactable;
		interactable2.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable2.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate(InteractionComponent component, InteractableComponent interactableComponent)
		{
			if (IsEnabled.Value)
			{
				component.Entity.ZiplineUserComponent.StartZipline(this);
			}
		});
		AnimateShot();
	}

	private void AnimateShot()
	{
		RopeSlack.Visible = true;
		RopeStraight.Visible = false;
		if (Entity.NetworkComponent.HasAuthority())
		{
			IsEnabled.Value = false;
		}
		Entity.LineComponent.UpdateVisualProgress(0f);
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				Entity.LineComponent.UpdateVisualProgress(ShootCurve.Sample(p));
				Projectile.GlobalPosition = StartPosition.Value.Lerp(EndPosition.Value, p);
			}
		}, delegate
		{
			if (this.IsValid())
			{
				Entity.LineComponent.UpdateVisualProgress(1f);
				if (Entity.NetworkComponent.HasAuthority())
				{
					IsEnabled.Value = true;
				}
				HitParticles.GlobalPosition = EndPosition.Value;
				HitParticles.Emitting = true;
				RopeSlack.Visible = false;
				RopeStraight.Visible = true;
				ImpactSound.Play(EndPosition.Value);
				FlyingAudioPlayer.Stop();
			}
		}, ShootAnimationDuration);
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
		return ComponentType.ZiplineComponent;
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
