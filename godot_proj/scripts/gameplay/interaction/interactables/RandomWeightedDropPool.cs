using Godot;

[GlobalClass]
public partial class RandomWeightedDropPool : Resource
{
	[Export(PropertyHint.None, "")]
	public RandomWeightedScene[] Pool;

	public PackedScene GetRandomScene(ulong seed, DropType type = DropType.Normal)
	{
		int totalWeight = 0;
		RandomWeightedScene[] pool = Pool;
		foreach (RandomWeightedScene scene in pool)
		{
			totalWeight += scene.GetWeight(type);
		}
		int randomWeight = new Pcg32(seed).Next(0, totalWeight);
		int currentWeight = 0;
		pool = Pool;
		foreach (RandomWeightedScene scene2 in pool)
		{
			currentWeight += scene2.GetWeight(type);
			if (randomWeight < currentWeight)
			{
				return scene2.Scene;
			}
		}
		return null;
	}
}
