using Godot;

public partial class StencilViewportManager : SubViewport
{
	[Export(PropertyHint.None, "")]
	private SubViewport StencilViewport;

	[Export(PropertyHint.None, "")]
	private Camera3D StencilCamera;

	public override void _Process(double delta)
	{
		Viewport viewport = GetParent().GetViewport();
		Camera3D currentCamera = viewport.GetCamera3D();
		if (StencilViewport.Size != viewport.GetVisibleRect().Size)
		{
			StencilViewport.SetSize((Vector2I)viewport.GetVisibleRect().Size);
			GD.Print("Update Stencil Viewport Size");
		}
		if (StencilViewport.GetScaling3DScale() != viewport.GetScaling3DScale())
		{
			StencilViewport.SetScaling3DScale(viewport.GetScaling3DScale());
			GD.Print("Update Stencil Viewport 3D Scaling");
		}
		if (currentCamera != null)
		{
			StencilCamera.Fov = currentCamera.Fov;
			StencilCamera.GlobalTransform = currentCamera.GlobalTransform;
		}
	}
}
