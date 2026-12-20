using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableDogHoleComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public ProgressionMode ProgressionMode;

	[Export(PropertyHint.None, "")]
	public byte TargetGameModeIndex;

	[Export(PropertyHint.None, "")]
	public DifficultyLevel DifficultyLevel = DifficultyLevel.Normal;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableLocked;

	[Export(PropertyHint.None, "")]
	public InteractableComponent InteractableUnlocked;

	[Export(PropertyHint.None, "")]
	public bool DisableIfDifficultyIsUnlocked;

	[Export(PropertyHint.None, "")]
	public Node3D Lid;

	[Export(PropertyHint.None, "")]
	public Vector3 LidRotationClosed;

	[Export(PropertyHint.None, "")]
	public Vector3 LidRotationOpen;

	[Export(PropertyHint.None, "")]
	public Node3D Chains;

	[Export(PropertyHint.None, "")]
	public Node3D[] ShowOnLocked;

	[Export(PropertyHint.None, "")]
	public Node3D[] ShowOnUnLocked;

	private float _updateTimer;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		InteractableComponent interactableUnlocked = InteractableUnlocked;
		interactableUnlocked.OnLocalInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactableUnlocked.OnLocalInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (TargetGameModeIndex == 0)
			{
				GameStartProgressionUIController.Instance.Show();
			}
			else if (TargetGameModeIndex == 1)
			{
				GameStartChallengeUIController.Instance.Show();
			}
			else if (TargetGameModeIndex == 2)
			{
				CustomGameModeUIController.Instance.Show();
			}
			else if (TargetGameModeIndex == 3)
			{
				GameStartProgressionUIController.Instance.Show();
			}
		});
		UpdateState();
	}

	public override void _Process(double delta)
	{
		_updateTimer += (float)delta;
		if (_updateTimer > 1f)
		{
			UpdateState();
		}
	}

	private void UpdateState()
	{
		bool isUnlocked = GetIsUnlocked();
		if (DisableIfDifficultyIsUnlocked)
		{
			foreach (Player player in PlayerManager.Instance.GetAllPlayer())
			{
				if (player.IsValid() && player.PlayerProgressionComponent.IsModeUnlocked(ProgressionMode.Progression))
				{
					isUnlocked = false;
					break;
				}
			}
		}
		if (InteractableLocked.IsValid())
		{
			InteractableLocked.IsInteractable = !isUnlocked;
		}
		InteractableUnlocked.IsInteractable = isUnlocked;
		if (Lid.IsValid())
		{
			Lid.Rotation = (isUnlocked ? LidRotationOpen : LidRotationClosed);
			Chains.SetVisible(!isUnlocked);
		}
		if (ShowOnLocked.IsNotNullAndEmpty())
		{
			Node3D[] showOnLocked = ShowOnLocked;
			for (int i = 0; i < showOnLocked.Length; i++)
			{
				showOnLocked[i].Visible = !isUnlocked;
			}
		}
		if (ShowOnUnLocked.IsNotNullAndEmpty())
		{
			Node3D[] showOnLocked = ShowOnUnLocked;
			for (int i = 0; i < showOnLocked.Length; i++)
			{
				showOnLocked[i].Visible = isUnlocked;
			}
		}
	}

	private bool GetIsUnlocked()
	{
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			if (player.IsValid() && player.PlayerProgressionComponent.IsModeUnlocked(ProgressionMode))
			{
				return true;
			}
		}
		return false;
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
		return ComponentType.InteractableDogHoleComponent;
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
