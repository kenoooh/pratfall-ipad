using Godot;

public partial class SessionAllocationRecorder : Node
{
	public const string EnableFlag = "--qh-session-allocations";

	private const double FoldIntervalSeconds = 10.0;

	private const double WriteIntervalSeconds = 60.0;

	public override void _Ready()
	{
	}
}
