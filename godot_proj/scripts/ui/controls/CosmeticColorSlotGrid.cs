using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

[GlobalClass]
public partial class CosmeticColorSlotGrid : MarginContainer
{
	[Export(PropertyHint.None, "")]
	public PlayerColorsConfig Colors;

	[Export(PropertyHint.None, "")]
	public PackedScene CosmeticItemEntryScene;

	[Export(PropertyHint.None, "")]
	public GridContainer GridControl;

	[Export(PropertyHint.None, "")]
	public Label Label;

	public Action<CosmeticColorSlotGrid, int> OnSelectedColor;

	public Func<int, bool> IsCurrentlySelectedColor;

	private List<CosmeticColorItemEntry> _addedControls = new List<CosmeticColorItemEntry>();

	public Control FirstControl => _addedControls[0];

	public List<CosmeticColorItemEntry> AddedControls => _addedControls;

	public void UpdateUI()
	{
		foreach (CosmeticColorItemEntry addedControl in _addedControls)
		{
			addedControl.QueueFree();
		}
		_addedControls.Clear();
		for (int i = 0; i < Colors.Colors.Length; i++)
		{
			CosmeticColorItemEntry entry = (CosmeticColorItemEntry)CosmeticItemEntryScene.Instantiate(PackedScene.GenEditState.Disabled);
			entry.Background.SelfModulate = Colors.Colors[i];
			int index = i;
			entry.Pressed += delegate
			{
				OnEntryPressed(index, entry);
			};
			entry.ToggleMode = IsCurrentlySelectedColor(index);
			entry.SetPressedNoSignal(IsCurrentlySelectedColor(index));
			DeferredManager.Instance.Schedule(delegate
			{
				GridControl.AddChild(entry, forceReadableName: false, InternalMode.Disabled);
			});
			_addedControls.Add(entry);
		}
		if (Colors.Colors.Length > 1)
		{
			DeferredManager.Instance.Schedule(delegate
			{
				_addedControls[0].FocusNeighborLeft = "../" + _addedControls.Last().Name;
				_addedControls.Last().FocusNeighborRight = "../" + _addedControls.First().Name;
			});
		}
	}

	public void Randomize()
	{
		int index = GD.RandRange(0, _addedControls.Count - 1);
		OnEntryPressed(index, _addedControls[index]);
	}

	private void OnEntryPressed(int colorIndex, CosmeticColorItemEntry entry)
	{
		OnSelectedColor?.Invoke(this, colorIndex);
		foreach (CosmeticColorItemEntry addedControl in _addedControls)
		{
			addedControl.ToggleMode = addedControl == entry;
			addedControl.SetPressedNoSignal(addedControl == entry);
		}
	}
}
