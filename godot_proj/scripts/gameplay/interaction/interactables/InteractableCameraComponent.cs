using System;
using System.Runtime.CompilerServices;
using Godot;

[RequireComponent<NetworkComponent>]
[GlobalClass]
[Icon("res://addons/tdd_shared_code/editor/icons/component.svg")]
public partial class InteractableCameraComponent : Node, IComponent, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public InteractableComponent Interactable;

	[Export(PropertyHint.None, "")]
	public float Delay = 5f;

	[Export(PropertyHint.None, "")]
	public float FlashDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float FlashFadeDuration = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip TimerSound;

	[Export(PropertyHint.None, "")]
	public AudioClip TakePictureSound;

	[Export(PropertyHint.None, "")]
	public Node3D CameraPosition;

	[Export(PropertyHint.None, "")]
	public Node3D Camera;

	[Export(PropertyHint.None, "")]
	public ColorRect WhiteFlash;

	[Export(PropertyHint.None, "")]
	public CanvasLayer WhiteFlashCanvas;

	[Export(PropertyHint.None, "")]
	public Label3D CountdownLabel;

	[Export(PropertyHint.None, "")]
	public Color TargetFadeColor = Colors.White;

	private bool _isCountingDown;

	private IEntity __internalEntity;

	public IEntity Entity => EcsHelper.GetEntityRef(ref __internalEntity, this);

	public void OnStart()
	{
		CountdownLabel.Text = "";
		Camera.GlobalPosition = CameraPosition.GlobalPosition;
		InteractableComponent interactable = Interactable;
		interactable.OnInteraction = (Action<InteractionComponent, InteractableComponent>)Delegate.Combine(interactable.OnInteraction, (Action<InteractionComponent, InteractableComponent>)delegate
		{
			if (!_isCountingDown)
			{
				_isCountingDown = true;
				Interactable.IsInteractable = false;
				CountdownLabel.Text = $"{Delay}";
				for (int i = 0; (float)i < Delay; i++)
				{
					int second = (int)(Delay - (float)i);
					WaitJob.Create(delegate
					{
						if (this.IsValid())
						{
							CountdownLabel.Text = $"{second}";
							TimerSound.Play(CameraPosition.GlobalPosition);
						}
					}, i);
				}
				WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						TakePicture();
					}
				}, Delay);
				WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						AnimateFlash();
					}
				}, Delay - FlashFadeDuration * 2f);
			}
		});
	}

	private void AnimateFlash()
	{
		WhiteFlashCanvas.Visible = true;
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				WhiteFlash.Color = Colors.Transparent.Lerp(TargetFadeColor, p);
			}
		}, null, FlashFadeDuration);
		WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				Player.LocalPlayer.SetNodesHiddenLocally(hidden: false);
				bool wasInteractionEnabled = Player.LocalPlayer.InteractionComponent.IsEnabled;
				Player.LocalPlayer.InteractionComponent.IsEnabled = false;
				UpdatePlayerNameSize(useSettings: false);
				WaitJob.Create(delegate
				{
					if (this.IsValid())
					{
						if (!Player.LocalPlayer.DeathComponent.IsDead())
						{
							Player.LocalPlayer.SetNodesHiddenLocally(hidden: true);
							UpdatePlayerNameSize();
						}
						Player.LocalPlayer.InteractionComponent.IsEnabled = wasInteractionEnabled;
					}
					LerpJob.Create(delegate(LerpJob lerpJob, float p)
					{
						if (this.IsValid())
						{
							WhiteFlash.Color = TargetFadeColor.Lerp(Colors.Transparent, p);
						}
					}, delegate
					{
						if (this.IsValid())
						{
							WhiteFlashCanvas.Visible = false;
						}
					}, FlashFadeDuration);
				}, FlashDuration);
			}
		}, FlashFadeDuration);
	}

	private void UpdatePlayerNameSize(bool useSettings = true, NameTagSize size = NameTagSize.None)
	{
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			item.UpdateNameplateVisibility(useSettings, size);
		}
	}

	private void TakePicture()
	{
		CountdownLabel.Text = "";
		Interactable.IsInteractable = true;
		_isCountingDown = false;
		TakePictureSound.Play(CameraPosition.GlobalPosition);
		Entity.ScreenshotComponent.TakePhoto();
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
		return ComponentType.InteractableCameraComponent;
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
