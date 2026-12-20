using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.Collections;

[GlobalClass]
public partial class GameplayTagContainer : Resource
{
	[Export(PropertyHint.None, "")]
	public bool CreateTagInstanceOnReady;

	[Export(PropertyHint.None, "")]
	public Array<GameplayTag> Tags = new Array<GameplayTag>();

	private bool _isInitialized;

	public void Init()
	{
		if (_isInitialized)
		{
			return;
		}
		_isInitialized = true;
		if (!CreateTagInstanceOnReady || Tags == null)
		{
			return;
		}
		for (int i = 0; i < Tags.Count; i++)
		{
			if (Tags[i].IsValid())
			{
				Tags[i] = Tags[i].Duplicate() as GameplayTag;
			}
		}
	}

	public void InternalAddTag(GameplayTag tag)
	{
		if (!InternalHasTag(tag))
		{
			Tags.Add(tag);
		}
	}

	public void InternalRemoveTag(GameplayTag tag)
	{
		Tags.Remove(tag);
	}

	public bool InternalHasTag(GameplayTag tag)
	{
		foreach (GameplayTag tag2 in Tags)
		{
			if (object.Equals(tag2, tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyTag(IEnumerable<GameplayTag> tags)
	{
		foreach (GameplayTag tag in tags)
		{
			if (InternalHasTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAllTags(IEnumerable<GameplayTag> tags)
	{
		foreach (GameplayTag tag in tags)
		{
			if (!InternalHasTag(tag))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<GameplayTag> GetTags()
	{
		return Tags;
	}

	public int GetTagCount()
	{
		return Tags.Count;
	}

	public override string ToString()
	{
		return string.Join(", ", Tags.Select((GameplayTag t) => t.ToString()));
	}
}
