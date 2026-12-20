using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class HudMarkerUIController : Control, ILifecycleHandler
{
	public static HudMarkerUIController Instance;

	private readonly List<HudMarkerComponent> _markers = new List<HudMarkerComponent>();

	private readonly List<Control> _markerControls = new List<Control>();

	private Action<HudMarkerComponent> _getInstancesCallback;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
		if (_getInstancesCallback == null)
		{
			_getInstancesCallback = OnGetInstances;
		}
	}

	public override void _Process(double delta)
	{
		if (!Player.LocalPlayer.IsValid() || !GetViewport().GetCamera3D().IsValid())
		{
			return;
		}
		for (int i = 0; i < _markers.Count; i++)
		{
			if (!_markers[i].IsValid())
			{
				_markerControls[i].QueueFree();
				_markers.RemoveAt(i);
				_markerControls.RemoveAt(i);
				i--;
			}
		}
		NodeInstanceRegistry.Instance.GetInstances(_getInstancesCallback);
	}

	private void OnGetInstances(HudMarkerComponent marker)
	{
		if (!_markers.Contains(marker))
		{
			marker.Control.Reparent(this);
			_markers.Add(marker);
			_markerControls.Add(marker.Control);
		}
		if (ShouldShowMarker(marker))
		{
			marker.Control.Visible = true;
			if (ConvertWorldPositionToScreenPosition(marker.GlobalPosition, out var screenPos))
			{
				marker.Control.GlobalPosition = screenPos - marker.Control.PivotOffset;
			}
			else if (marker.ShowOffScreenAtBorder)
			{
				Vector2 pos = SnapScreenPositionToBorders(marker.GlobalPosition) - marker.Control.PivotOffset;
				pos.X = Mathf.Clamp(pos.X, 0f, base.Size.X - marker.Control.Size.X);
				pos.Y = Mathf.Clamp(pos.Y, 0f, base.Size.Y - marker.Control.Size.Y);
				marker.Control.GlobalPosition = pos;
			}
			else
			{
				marker.Control.Visible = false;
			}
		}
		else
		{
			marker.Control.Visible = false;
		}
	}

	private bool ShouldShowMarker(HudMarkerComponent marker)
	{
		if (!marker.Enabled)
		{
			return false;
		}
		if (marker.MaxDistance > 0f && Player.LocalPlayer.GlobalPosition.DistanceSquaredTo(marker.GlobalPosition) > marker.MaxDistance * marker.MaxDistance)
		{
			return false;
		}
		if (marker.MinDistance > 0f && Player.LocalPlayer.GlobalPosition.DistanceSquaredTo(marker.GlobalPosition) < marker.MinDistance * marker.MinDistance)
		{
			return false;
		}
		return true;
	}

	private bool ConvertWorldPositionToScreenPosition(Vector3 worldPos, out Vector2 screenPos)
	{
		Camera3D camera = GetViewport().GetCamera3D();
		screenPos = camera.UnprojectPosition(worldPos);
		if (worldPos.DistanceSquaredTo(camera.GlobalPosition) > 1600f)
		{
			worldPos = (worldPos - camera.GlobalPosition).Normalized() * 40f + camera.GlobalPosition;
		}
		return camera.IsPositionInFrustum(worldPos);
	}

	private Vector2 SnapScreenPositionToBorders(Vector3 worldPos)
	{
		Camera3D camera = GetViewport().GetCamera3D();
		Vector2 vector = base.Size / 2f;
		Vector3 toTarget = (worldPos - camera.GlobalPosition).Normalized();
		Vector3 dirCam = camera.GlobalTransform.Basis.Inverse() * toTarget;
		Vector2 dir = new Vector2(dirCam.X, 0f - dirCam.Y).Normalized();
		if (dir.IsEqualApprox(Vector2.Zero))
		{
			dir = Vector2.Down;
		}
		Vector2 half = vector;
		Vector2 borderPos = vector + dir * half.Length();
		return new Vector2(Mathf.Clamp(borderPos.X, 0f, base.Size.X), Mathf.Clamp(borderPos.Y, 0f, base.Size.Y));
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
