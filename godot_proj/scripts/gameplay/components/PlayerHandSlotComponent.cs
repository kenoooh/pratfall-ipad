using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class PlayerHandSlotComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D[] Slots;

	[Export(PropertyHint.None, "")]
	public int EmptySlot = -1;

	[Export(PropertyHint.None, "")]
	public int PickaxeSlot;

	[Export(PropertyHint.None, "")]
	public int HornSlot = 1;

	private NetworkVarInt _currentSelectedSlot = new NetworkVarInt(-1);

	private IEntity __internalEntity;

	public bool IsEmpty => _currentSelectedSlot.Value == EmptySlot;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnReady()
	{
		Entity.NetworkComponent.RegisterVar(_currentSelectedSlot);
		_currentSelectedSlot.OnValueChanged += delegate(int i)
		{
			InternalSetCurrentSlot(i);
		};
	}

	public void SetCurrentSlot(int slot)
	{
		_currentSelectedSlot.Value = slot;
	}

	private void InternalSetCurrentSlot(int slot)
	{
		for (int i = 0; i < Slots.Length; i++)
		{
			if (Slots[i].IsValid())
			{
				Slots[i].Visible = i == slot;
			}
		}
		Entity.PlayerAnimationComponent.SetHoldingPickaxeOrHorn(slot != EmptySlot);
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
		return ComponentType.PlayerHandSlotComponent;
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
