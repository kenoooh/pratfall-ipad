using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class NetworkSelectUIViewController : UIViewControllerBase, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Button NativeButton;

	[Export(PropertyHint.None, "")]
	public Button EosButton;

	[Export(PropertyHint.None, "")]
	public Label EosErrorLabel;

	private bool _isLoading;

	public override void ViewDidAppear()
	{
		base.ViewDidAppear();
		_isLoading = false;
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		if (!InputManager.IsCursorVisible || !this.IsValid())
		{
			return;
		}
		if (Input.IsActionJustPressed(InputActions.UiCancel))
		{
			WaitFrameJob.Create(delegate
			{
				if (this.IsValid())
				{
					GetViewport().SetInputAsHandled();
					Hide();
				}
			}, 1uL);
		}
		NativeButton.Disabled = !Network.IsConnectionBackendAvailable(NetworkBackendType.Native);
		bool isEosAvailable = Network.IsConnectionBackendAvailable(NetworkBackendType.Eos);
		EosButton.Disabled = !isEosAvailable;
		EosErrorLabel.Visible = !isEosAvailable;
	}

	private void OnNativeButtonClicked()
	{
		if (!_isLoading && MainMenuUIViewController.Instance.IsValid())
		{
			_isLoading = true;
			MainMenuUIViewController.Instance.HostSession(NetworkBackendType.Native);
		}
	}

	private void OnEosButtonClicked()
	{
		if (!_isLoading && MainMenuUIViewController.Instance.IsValid())
		{
			_isLoading = true;
			MainMenuUIViewController.Instance.HostSession(NetworkBackendType.Eos);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
