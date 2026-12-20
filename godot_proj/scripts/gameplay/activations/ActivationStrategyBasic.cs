#define QH_CRASH_REPORTER_ENABLED
using System;
using Godot;

[GlobalClass]
public partial class ActivationStrategyBasic : ActivationStrategy
{
	[Export(PropertyHint.None, "")]
	public bool OnReady;

	[Export(PropertyHint.None, "")]
	public bool OnDrop;

	[Export(PropertyHint.None, "")]
	public bool OnThrow;

	[Export(PropertyHint.None, "")]
	public bool OnPickup;

	[Export(PropertyHint.None, "")]
	public bool OnContact;

	[Export(PropertyHint.None, "")]
	public bool OnContactAfterThrow;

	[Export(PropertyHint.None, "")]
	public bool OnDeath;

	[Export(PropertyHint.None, "")]
	public bool OnDestroy;

	[Export(PropertyHint.None, "")]
	public bool OnExplosion;

	private bool _wasThrown;

	private InteractableComponent _interactable;

	private ContactListenerComponent _contactListener;

	private DeathComponent _deathComponent;

	private ExplosionComponent _explosionComponent;

	protected override void OnSetup(IComponent component)
	{
		if ((OnContact || OnContactAfterThrow) && Entity.ContactListenerComponent.IsValid())
		{
			_contactListener = Entity.ContactListenerComponent;
			ContactListenerComponent contactListener = _contactListener;
			contactListener.OnNewContact = (Action<PhysicsContact>)Delegate.Combine(contactListener.OnNewContact, new Action<PhysicsContact>(OnNewContact));
		}
		if (OnDeath && Entity.DeathComponent.IsValid())
		{
			_deathComponent = Entity.DeathComponent;
			DeathComponent deathComponent = _deathComponent;
			deathComponent.OnDeath = (Action)Delegate.Combine(deathComponent.OnDeath, new Action(OnDeathCallback));
		}
		if (OnExplosion && Entity.ExplosionComponent.IsValid())
		{
			_explosionComponent = Entity.ExplosionComponent;
			ExplosionComponent explosionComponent = _explosionComponent;
			explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Combine(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosionCalback));
		}
		if (component is InteractableComponent interactable)
		{
			_interactable = interactable;
			InteractableComponent interactable2 = _interactable;
			interactable2.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Combine(interactable2.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
			InteractableComponent interactable3 = _interactable;
			interactable3.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Combine(interactable3.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
		}
		if (OnReady)
		{
			CallActivate();
		}
	}

	private void OnExplosionCalback(ExplosionComponent obj)
	{
		if (OnExplosion)
		{
			CallActivate();
		}
	}

	private void OnDeathCallback()
	{
		if (OnDeath)
		{
			CallActivate();
		}
	}

	protected override void OnCleanup()
	{
		try
		{
			if (OnDestroy)
			{
				CallActivate();
			}
			if (_contactListener.IsValid())
			{
				ContactListenerComponent contactListener = _contactListener;
				contactListener.OnNewContact = (Action<PhysicsContact>)Delegate.Remove(contactListener.OnNewContact, new Action<PhysicsContact>(OnNewContact));
			}
			if (_deathComponent.IsValid())
			{
				DeathComponent deathComponent = _deathComponent;
				deathComponent.OnDeath = (Action)Delegate.Remove(deathComponent.OnDeath, new Action(OnDeathCallback));
			}
			if (_explosionComponent.IsValid())
			{
				ExplosionComponent explosionComponent = _explosionComponent;
				explosionComponent.OnExplosion = (Action<ExplosionComponent>)Delegate.Remove(explosionComponent.OnExplosion, new Action<ExplosionComponent>(OnExplosionCalback));
			}
			if (_interactable.IsValid())
			{
				InteractableComponent interactable = _interactable;
				interactable.OnDropped = (Action<InteractableComponent, InteractableHolderComponent, bool>)Delegate.Remove(interactable.OnDropped, new Action<InteractableComponent, InteractableHolderComponent, bool>(OnDropped));
				InteractableComponent interactable2 = _interactable;
				interactable2.OnPickedUp = (Action<InteractableComponent, InteractableHolderComponent>)Delegate.Remove(interactable2.OnPickedUp, new Action<InteractableComponent, InteractableHolderComponent>(OnPickedUp));
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	private void OnPickedUp(InteractableComponent interactable, InteractableHolderComponent holder)
	{
		if (OnPickup)
		{
			CallActivate();
		}
	}

	private void OnDropped(InteractableComponent interactable, InteractableHolderComponent holder, bool wasThrown)
	{
		_wasThrown = wasThrown;
		if (wasThrown)
		{
			if (OnThrow)
			{
				CallActivate();
			}
		}
		else if (OnDrop)
		{
			CallActivate();
		}
	}

	private void OnNewContact(PhysicsContact obj)
	{
		if (OnContact)
		{
			CallActivate();
		}
		if (OnContactAfterThrow && _wasThrown)
		{
			CallActivate();
		}
	}
}
