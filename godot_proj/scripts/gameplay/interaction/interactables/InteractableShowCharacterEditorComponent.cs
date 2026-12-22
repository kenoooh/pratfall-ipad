using System;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableShowCharacterEditorComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public Node3D[] NodesToHide;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactable = Interactable;
		interactable.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			CharacterEditorUIController.Instance.Show();
		});
	}

	public override void _Process(double delta)
	{
		CharacterEditorUIController editor = CharacterEditorUIController.Instance;
		if (editor == null || !editor.IsValid() || NodesToHide == null)
		{
			return;
		}
		Node3D[] nodesToHide = NodesToHide;
		for (int i = 0; i < nodesToHide.Length; i++)
		{
			if (nodesToHide[i] != null && nodesToHide[i].IsValid())
			{
				nodesToHide[i].Visible = !editor.IsVisible();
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
		return ComponentType.InteractableShowCharacterEditorComponent;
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
