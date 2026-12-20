using Godot;

[GlobalClass]
public partial class Event : Resource
{
	public delegate void EventTriggered(object payload);

	public int TriggeredCount { get; private set; }

	private event EventTriggered Triggered;

	public void Trigger(object payload = null)
	{
		if (Triggered != null)
		{
			TriggeredCount++;
			Triggered(payload);
		}
	}

	public void Register(EventTriggered callback)
	{
		Triggered += callback;
	}

	public void Unregister(EventTriggered callback)
	{
		Triggered -= callback;
	}
}
