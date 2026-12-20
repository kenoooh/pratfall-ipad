using Godot.Collections;

public class CCEffectInstance
{
	public CCEffect Effect;

	public Dictionary Payload;

	public int RetryCount;

	public double Time;

	public string Username;

	public CCEffectInstance(CCEffect effect, Dictionary payload, string username)
	{
		Username = username;
		Effect = effect;
		Payload = payload;
		RetryCount = 0;
	}
}
