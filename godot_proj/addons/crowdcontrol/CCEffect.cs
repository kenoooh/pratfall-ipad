using Godot;

[GlobalClass]
public partial class CCEffect : Resource
{
	[Export(PropertyHint.None, "")]
	public string Id;

	[Export(PropertyHint.None, "")]
	public string TricksId;

	[Export(PropertyHint.None, "")]
	public bool Visible = true;

	[Export(PropertyHint.None, "")]
	public bool Sellable = true;

	[Export(PropertyHint.None, "")]
	public bool PoolingDisabled;

	[Export(PropertyHint.None, "")]
	public CCEffectMorality Morality;

	[Export(PropertyHint.None, "")]
	public string DisplayName;

	[Export(PropertyHint.None, "")]
	public string Description;

	[Export(PropertyHint.None, "")]
	public int Price = 10;

	[Export(PropertyHint.None, "")]
	public int RetryCount = 5;

	[Export(PropertyHint.None, "")]
	public float RetryDelay = 3f;

	[Export(PropertyHint.None, "")]
	public string[] Categories;

	public virtual CCEffectResult Trigger(string username)
	{
		return CCEffectResult.FAILURE;
	}

	public virtual bool CanRun()
	{
		return false;
	}
}
