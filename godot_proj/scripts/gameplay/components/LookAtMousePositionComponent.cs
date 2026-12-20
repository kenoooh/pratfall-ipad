using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class LookAtMousePositionComponent : Node, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Node3D EyeTarget;

	[Export(PropertyHint.None, "")]
	public Node3D ForwardEyeTarget;

	[Export(PropertyHint.None, "")]
	public float Distance = 2f;

	[Export(PropertyHint.None, "")]
	public PhysicalBoneSimulator3D BoneSimulator;

	[Export(PropertyHint.None, "")]
	public float LerpSpeed = 20f;

	public bool LookForward;

	public void OnStart()
	{
		BoneSimulator.PhysicalBonesStartSimulation();
	}

	public override void _Process(double delta)
	{
		float weight = Mathf.Min(LerpSpeed * (float)delta, 1f);
		if (LookForward)
		{
			EyeTarget.GlobalPosition = EyeTarget.GlobalPosition.Lerp(ForwardEyeTarget.GlobalPosition, weight);
			return;
		}
		Camera3D camera = GetViewport().GetCamera3D();
		Vector2 mousePos = GetViewport().GetMousePosition();
		if (InputManager.LastInputType == InputType.Gamepad)
		{
			Control focused = GetViewport().GuiGetFocusOwner();
			if (focused.IsValid())
			{
				mousePos = focused.GlobalPosition + focused.Size * 0.5f;
			}
		}
		if (camera.IsValid())
		{
			Vector3 rayOrigin = camera.ProjectRayOrigin(mousePos);
			Vector3 rayDirection = camera.ProjectRayNormal(mousePos);
			Vector3 point = rayOrigin + rayDirection * Distance;
			EyeTarget.GlobalPosition = EyeTarget.GlobalPosition.Lerp(point, weight);
		}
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
