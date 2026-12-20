using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class StoryPanelUIController : UIViewControllerBase, ILifecycleHandler
{
	public static StoryPanelUIController Instance;

	[Export(PropertyHint.None, "")]
	public TextureRect Panel;

	[Export(PropertyHint.None, "")]
	public Vector2 RandomRotation = new Vector2(-5f, 5f);

	[Export(PropertyHint.None, "")]
	public Control Controls;

	[Export(PropertyHint.None, "")]
	public Control ShowGamepadControl;

	[Export(PropertyHint.None, "")]
	public Control ShowKeyboardControl;

	private InputSource _lastInputSource;

	private Texture2D[] _storyPanels;

	private int _currentPanel;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (IsVisible() && InputManager.IsCursorVisible)
		{
			if (Input.IsActionJustPressed(InputActions.UiLeft))
			{
				PreviousPanel();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			else if (Input.IsActionJustPressed(InputActions.UiRight) || Input.IsActionJustPressed(InputActions.UiAccept))
			{
				NextPanel();
				UISoundManager.Instance.Play(UISoundType.Click);
			}
			UpdateInputChange();
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !InputManager.IsCursorVisible || !inputEvent.IsActionReleased(InputActions.UiCancel))
		{
			return;
		}
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid())
			{
				GetViewport().SetInputAsHandled();
				Skip();
			}
		}, 1uL);
	}

	public void UpdateInputChange()
	{
		InputSource inputSource = InputManager.LastInputSource;
		if (inputSource != _lastInputSource)
		{
			if (InputManager.IsInputSourceGamepad(inputSource))
			{
				ShowKeyboardControl.Visible = false;
				ShowGamepadControl.Visible = true;
			}
			if (InputManager.IsInputSourceKeyboardOrMouse(inputSource) || InputManager.IsInputSourceTouch(inputSource))
			{
				ShowGamepadControl.Visible = false;
				ShowKeyboardControl.Visible = true;
			}
		}
	}

	public void ShowStoryPanels(Texture2D[] panels, bool showControls = true)
	{
		Controls.Visible = showControls;
		_currentPanel = 0;
		_storyPanels = panels;
		if (PlayerHudController.Instance.IsValid())
		{
			PlayerHudController.Instance.SetVisible(isVisible: false);
		}
		ShowPanel(0);
		Show();
	}

	public override void Show()
	{
		if (!IsVisible())
		{
			InputManager.Instance.RequestShowCursor(this);
		}
		base.Show();
	}

	public override void Hide()
	{
		if (IsVisible())
		{
			InputManager.Instance.ReleaseShowCursor(this);
			if (PlayerHudController.Instance.IsValid())
			{
				PlayerHudController.Instance.SetVisible(isVisible: true);
			}
			_storyPanels = null;
			Panel.Texture = null;
		}
		base.Hide();
	}

	private void ShowPanel(int index)
	{
		if (Panel.IsValid() && _storyPanels != null)
		{
			if (index >= 0 && index < _storyPanels.Length)
			{
				Panel.Texture = _storyPanels[index];
			}
			Panel.RotationDegrees = (float)GD.RandRange(RandomRotation.X, RandomRotation.Y);
		}
	}

	private void NextPanel()
	{
		if (_storyPanels != null)
		{
			_currentPanel++;
			if (_currentPanel < _storyPanels.Length)
			{
				ShowPanel(_currentPanel);
			}
			else
			{
				Hide();
			}
		}
	}

	private void PreviousPanel()
	{
		if (_currentPanel != 0)
		{
			_currentPanel = Mathf.Max(0, _currentPanel - 1);
			ShowPanel(_currentPanel);
		}
	}

	private void Skip()
	{
		Hide();
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
