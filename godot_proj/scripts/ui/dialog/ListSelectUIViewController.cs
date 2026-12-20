using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class ListSelectUIViewController : UIViewControllerBase
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Label TitleLabel;

	[Export(PropertyHint.None, "")]
	public ScrollContainer ScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control ListControl;

	[Export(PropertyHint.None, "")]
	public Button CloseButton;

	[ExportGroup("Prefabs", "")]
	[Export(PropertyHint.None, "")]
	public PackedScene EntryPrefab;

	private readonly List<ListSelectEntryUIControl> _entries = new List<ListSelectEntryUIControl>();

	private int _entryCount;

	private int _currentIndex;

	private Action<int> _onSelected;

	public override void ViewDidAppear()
	{
		base.LastFocusedControl = null;
		DefaultFocusControl = ((_currentIndex >= 0 && _currentIndex < _entryCount) ? ((Control)_entries[_currentIndex]) : ((Control)CloseButton));
		base.ViewDidAppear();
		WaitFrameJob.Create(delegate
		{
			if (this.IsValid() && DefaultFocusControl.IsValid())
			{
				ScrollContainer.EnsureControlVisible(DefaultFocusControl);
			}
		}, 1uL);
		InputManager.Instance.RequestShowCursor(this);
	}

	public override void ViewDidDisappear()
	{
		base.ViewDidDisappear();
		InputManager.Instance.ReleaseShowCursor(this);
	}

	public override void OnUIUpdate(double delta)
	{
		base.OnUIUpdate(delta);
		for (int i = 0; i < _entryCount; i++)
		{
			_entries[i].OnUIUpdate(delta);
		}
	}

	public override void _Input(InputEvent inputEvent)
	{
		base._Input(inputEvent);
		if (!IsVisible() || !inputEvent.IsActionPressed(InputActions.UiCancel))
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

	public void Open(string title, IReadOnlyList<string> items, int currentIndex, Action<int> onSelected)
	{
		TitleLabel.Text = title;
		_currentIndex = currentIndex;
		_onSelected = onSelected;
		_entryCount = items.Count;
		for (int i = 0; i < _entryCount; i++)
		{
			if (i >= _entries.Count)
			{
				ListSelectEntryUIControl entry = EntryPrefab.Instantiate<ListSelectEntryUIControl>(PackedScene.GenEditState.Disabled);
				ListControl.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
				ListSelectEntryUIControl listSelectEntryUIControl = entry;
				listSelectEntryUIControl.OnButtonPressed = (Action)Delegate.Combine(listSelectEntryUIControl.OnButtonPressed, (Action)delegate
				{
					OnEntryPressed(entry.Index);
				});
				_entries.Add(entry);
			}
			_entries[i].Visible = true;
			_entries[i].Setup(i, items[i], i == currentIndex);
		}
		for (int i2 = _entryCount; i2 < _entries.Count; i2++)
		{
			_entries[i2].Visible = false;
		}
		UpdateFocusNeighbors();
		Show();
	}

	private void OnEntryPressed(int index)
	{
		if (IsVisible())
		{
			Action<int> onSelected = _onSelected;
			_onSelected = null;
			Hide();
			if (index != _currentIndex)
			{
				onSelected?.Invoke(index);
			}
		}
	}

	private void UpdateFocusNeighbors()
	{
		if (_entryCount == 0)
		{
			CloseButton.FocusNeighborTop = CloseButton.GetPath();
			CloseButton.FocusNeighborBottom = CloseButton.GetPath();
			return;
		}
		NodePath closePath = CloseButton.GetPath();
		for (int i = 0; i < _entryCount; i++)
		{
			ListSelectEntryUIControl listSelectEntryUIControl = _entries[i];
			NodePath selfPath = listSelectEntryUIControl.GetPath();
			listSelectEntryUIControl.FocusNeighborTop = ((i > 0) ? _entries[i - 1].GetPath() : closePath);
			listSelectEntryUIControl.FocusNeighborBottom = ((i < _entryCount - 1) ? _entries[i + 1].GetPath() : closePath);
			listSelectEntryUIControl.FocusNeighborLeft = selfPath;
			listSelectEntryUIControl.FocusNeighborRight = selfPath;
		}
		CloseButton.FocusNeighborTop = _entries[_entryCount - 1].GetPath();
		CloseButton.FocusNeighborBottom = _entries[0].GetPath();
	}
}
