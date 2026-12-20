using Godot;
using Godot.Collections;

[GlobalClass]
public partial class CrowdControlEffectMapping : Resource
{
	[Export(PropertyHint.None, "")]
	public bool LogJsonOnStart;

	[Export(PropertyHint.None, "")]
	public CCGenericEffect[] Effects;

	public void LogJson()
	{
		if (!LogJsonOnStart)
		{
			return;
		}
		Dictionary variant = new Dictionary();
		variant["meta"] = new Dictionary
		{
			{
				"connector",
				new Array<string>()
			},
			{ "emulator", "" },
			{ "guide", "" },
			{ "name", "Pratfall" },
			{ "notes", "" },
			{ "patch", false },
			{ "platform", "PC" },
			{ "safename", "" }
		};
		Dictionary effects = new Dictionary();
		CCGenericEffect[] effects2 = Effects;
		foreach (CCGenericEffect effect in effects2)
		{
			effects[effect.Id] = new Dictionary
			{
				{ "category", effect.Categories },
				{ "description", effect.Description },
				{
					"disabled",
					!effect.Visible
				},
				{
					"inactive",
					!effect.Sellable
				},
				{
					"moral",
					(effect.Morality == CCEffectMorality.Evil) ? (-1) : ((effect.Morality == CCEffectMorality.Good) ? 1 : 0)
				},
				{ "name", effect.DisplayName },
				{ "note", "" },
				{ "price", effect.Price },
				{ "sortName", "" },
				{ "unpoolable", effect.PoolingDisabled }
			};
		}
		variant["effects"] = new Dictionary { { "game", effects } };
		Json.Stringify(variant);
		string csv = "EventID;Name;Description;Category;Cost\n";
		effects2 = Effects;
		foreach (CCGenericEffect ccGenericEffect in effects2)
		{
			string category = "";
			if (ccGenericEffect.Categories != null)
			{
				category = string.Join(",", ccGenericEffect.Categories);
			}
			csv += $"{ccGenericEffect.TricksId};{ccGenericEffect.DisplayName};{ccGenericEffect.Description};{category};{ccGenericEffect.Price * 5}\n";
		}
	}
}
