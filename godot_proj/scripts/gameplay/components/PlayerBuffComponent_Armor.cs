using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerBuffComponent_Armor : PlayerBuffComponentBase, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public ushort ArmorAmount = 50;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public override void _Ready()
	{
		RegisterNetworkVars(Entity);
	}

	public void OnStart()
	{
		RegisterEvents();
	}

	public void OnDestroy()
	{
		UnregisterEvents();
	}

	protected override void OnEffectStart()
	{
		if (Entity.NetworkComponent.HasAuthority())
		{
			Entity.PlayerHealthComponent.SetArmor(ArmorAmount);
		}
	}

	protected override void OnEffectEnd()
	{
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
		return ComponentType.PlayerBuffComponent_Armor;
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
