using System;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class CreditsUIViewController : UIViewControllerBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public ScrollContainer MainScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control ContentRoot;

	[Export(PropertyHint.None, "")]
	public ButtonPromptControl BackButtonPrompt;

	[Export(PropertyHint.None, "")]
	public TextureRect LogoTexture;

	[Export(PropertyHint.None, "")]
	public Dictionary<string, Texture2D> LogoTextures;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	[ExportGroup("Scroll Settings", "")]
	[Export(PropertyHint.None, "")]
	public bool EnableAutoScroll;

	[Export(PropertyHint.None, "")]
	public float ScrollSpeed = 50f;

	[Export(PropertyHint.None, "")]
	public float ManualScrollSpeed = 700f;

	[Export(PropertyHint.None, "")]
	public float DelayBeforeStart = 3f;

	[Export(PropertyHint.None, "")]
	public float DelayAfterEnd = 3f;

	private InputSource _lastInputSource;

	private bool _scrolling;

	private double _startTime;

	private float _scrollPos;

	private double _passedTime;

	public override void _EnterTree()
	{
		base._EnterTree();
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Combine(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	public override void _Ready()
	{
		base._Ready();
		ResetScrolling();
		UpdateInputChange();
	}

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		ResetScrolling();
		Texture2D texture = LogoTextures["en"];
		if (LogoTextures.TryGetValue(SettingsManager.Current.General.Locale, out var logoTexture))
		{
			texture = logoTexture;
		}
		LogoTexture.Texture = texture;
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		ResetScrolling();
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (BackButtonPrompt.IsValid())
		{
			ButtonPromptControl backButtonPrompt = BackButtonPrompt;
			backButtonPrompt.OnButtonPressed = (Action<ButtonPromptControl>)Delegate.Remove(backButtonPrompt.OnButtonPressed, new Action<ButtonPromptControl>(OnButtonPressed));
		}
	}

	private void OnButtonPressed(ButtonPromptControl prompt)
	{
		CloseCreditsUI();
	}

	private void CloseCreditsUI()
	{
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				Hide();
			}
		}, 1uL);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (EnableAutoScroll)
		{
			UpdateAutoScroll(delta);
		}
		else
		{
			HandleManualScroll(delta);
		}
		UpdateInputChange();
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible || !inputEvent.IsActionPressed(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				Hide();
			}
		}, 1uL);
	}

	private void UpdateInputChange()
	{
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource != _lastInputSource)
		{
			if (InputManager.IsInputSourceGamepad(inputSource))
			{
				ShowKeyboardControl.Visible = false;
				ShowGamepadControl.Visible = true;
			}
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
			if (InputManager.IsInputSourceTouch(inputSource))
			{
				ShowKeyboardControl.Visible = true;
				ShowGamepadControl.Visible = false;
			}
		}
	}

	private void HandleManualScroll(double delta)
	{
		float inputDir = Input.GetActionStrength(InputActions.UiDown) - Input.GetActionStrength(InputActions.UiUp);
		if (Mathf.Abs(inputDir) > 0.1f)
		{
			_scrolling = true;
			_scrollPos += inputDir * ManualScrollSpeed * (float)delta;
			int maxScroll = (int)(MainScrollContainer.GetVScrollBar().MaxValue - MainScrollContainer.GetVScrollBar().Page);
			_scrollPos = Mathf.Clamp(_scrollPos, 0f, maxScroll);
			MainScrollContainer.ScrollVertical = (int)_scrollPos;
		}
	}

	private void ResetScrolling()
	{
		MainScrollContainer.ScrollVertical = 0;
		_scrolling = false;
		_startTime = (double)Time.GetTicksMsec() / 1000.0;
		_scrollPos = 0f;
		_passedTime = 0.0;
	}

	private void UpdateAutoScroll(double delta)
	{
		if (!_scrolling)
		{
			if (!((double)Time.GetTicksMsec() / 1000.0 - _startTime > (double)DelayBeforeStart))
			{
				return;
			}
			_scrolling = true;
		}
		_scrollPos += ScrollSpeed * (float)delta;
		MainScrollContainer.ScrollVertical = (int)_scrollPos;
		int maxScroll = (int)(MainScrollContainer.GetVScrollBar().MaxValue - MainScrollContainer.GetVScrollBar().Page);
		if (MainScrollContainer.ScrollVertical >= maxScroll)
		{
			_passedTime += delta;
			if (_passedTime >= (double)DelayAfterEnd)
			{
				Hide();
			}
		}
	}
}
