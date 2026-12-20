using System.Collections.Generic;
using Godot;

public partial class PlayerBuffBarController : HBoxContainer
{
	[Export(PropertyHint.None, "")]
	public PackedScene BuffBarControlScene;

	private IEntity _targetEntity;

	private IEntity _lastEntity;

	private List<BuffBarControl> _controls = new List<BuffBarControl>();

	private Node _targetNode;

	private IEntity GetTargetEntity()
	{
		if (_targetEntity != null && _targetNode.IsValid())
		{
			return _targetEntity;
		}
		return Player.LocalPlayer;
	}

	public void SetTargetEntity(IEntity entity)
	{
		_targetEntity = entity;
		_targetNode = entity as Node;
	}

	private void UpdateBuffBar()
	{
		foreach (BuffBarControl control in _controls)
		{
			control.QueueFree();
		}
		_controls.Clear();
		IEntity target = GetTargetEntity();
		if (target.IsEntityValid())
		{
			Helper.IterateChildrenRecursively(target as Node3D, (Node node) => false, delegate(PlayerBuffComponentBase cmp)
			{
				BuffBarControl buffBarControl = BuffBarControlScene.Instantiate<BuffBarControl>(PackedScene.GenEditState.Disabled);
				buffBarControl.SetPlayerBuffComponent(cmp);
				AddChild(buffBarControl, forceReadableName: false, InternalMode.Disabled);
				_controls.Add(buffBarControl);
			});
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (_lastEntity != GetTargetEntity())
		{
			_lastEntity = GetTargetEntity();
			UpdateBuffBar();
		}
		foreach (BuffBarControl control in _controls)
		{
			control.UpdateUI();
		}
	}
}
