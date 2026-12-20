using Godot;

[GlobalClass]
[Tool]
public partial class GameplayTag : Resource
{
	[Export(PropertyHint.None, "")]
	public string Tag { get; private set; }

	public override string ToString()
	{
		return Tag;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		GameplayTag other = (GameplayTag)obj;
		return Tag == other.Tag;
	}

	public override int GetHashCode()
	{
		return Tag?.GetHashCode() ?? 0;
	}
}
