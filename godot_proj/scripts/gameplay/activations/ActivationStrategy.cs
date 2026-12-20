using System;
using Godot;

[GlobalClass]
public abstract partial class ActivationStrategy : Resource
{
	[Export(PropertyHint.None, "")]
	public float ActivationDelay = -1f;

	public Action<IEntity, ActivationStrategy> OnActivate;

	protected IEntity Entity;

	public void Setup(IEntity entity, IComponent component)
	{
		Entity = entity;
		OnSetup(component);
	}

	public void Cleanup()
	{
		OnCleanup();
	}

	protected void CallActivate()
	{
		if (ActivationDelay < 0f)
		{
			OnActivate?.Invoke(Entity, this);
			return;
		}
		WaitJob.Create(delegate
		{
			if (this.IsValid() && Entity.IsEntityValid())
			{
				OnActivate?.Invoke(Entity, this);
			}
		}, ActivationDelay);
	}

	protected virtual void OnSetup(IComponent component)
	{
	}

	protected virtual void OnCleanup()
	{
	}
}
