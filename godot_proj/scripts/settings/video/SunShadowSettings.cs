using System.Collections.Generic;
using Godot;

public static class SunShadowSettings
{
	private struct SceneValues
	{
		public DirectionalLight3D.ShadowMode Mode;

		public float Split1;

		public float Split2;

		public float Split3;

		public bool BlendSplits;
	}

	private static readonly Dictionary<ulong, SceneValues> _sceneValues = new Dictionary<ulong, SceneValues>();

	private static ShadowQuality _quality = ShadowQuality.Medium;

	private static bool _isConnected;

	public static void Apply(SceneTree tree, ShadowQuality quality)
	{
		_quality = quality;
		if (!_isConnected && quality > ShadowQuality.Medium)
		{
			_isConnected = true;
			tree.NodeAdded += OnNodeAdded;
			tree.NodeRemoved += OnNodeRemoved;
		}
		foreach (Node item in tree.Root.FindChildren("*", "DirectionalLight3D", recursive: true, owned: false))
		{
			if (item is DirectionalLight3D light)
			{
				ApplyTo(light);
			}
		}
	}

	private static void OnNodeAdded(Node node)
	{
		if (node is DirectionalLight3D light)
		{
			ApplyTo(light);
		}
	}

	private static void OnNodeRemoved(Node node)
	{
		if (node is DirectionalLight3D light)
		{
			_sceneValues.Remove(light.GetInstanceId());
		}
	}

	private static void ApplyTo(DirectionalLight3D light)
	{
		ulong id = light.GetInstanceId();
		if (!_sceneValues.TryGetValue(id, out var scene))
		{
			if (_quality <= ShadowQuality.Medium)
			{
				return;
			}
			scene = new SceneValues
			{
				Mode = light.DirectionalShadowMode,
				Split1 = light.DirectionalShadowSplit1,
				Split2 = light.DirectionalShadowSplit2,
				Split3 = light.DirectionalShadowSplit3,
				BlendSplits = light.DirectionalShadowBlendSplits
			};
			_sceneValues[id] = scene;
		}
		DirectionalLight3D.ShadowMode mode = scene.Mode;
		float split1 = scene.Split1;
		float split2 = scene.Split2;
		float split3 = scene.Split3;
		bool blend = scene.BlendSplits;
		if (_quality == ShadowQuality.High)
		{
			blend = true;
			if (mode == DirectionalLight3D.ShadowMode.Parallel2Splits)
			{
				split1 = Mathf.Max(split1, 0.4f);
			}
		}
		else if (_quality >= ShadowQuality.VeryHigh)
		{
			blend = true;
			if (mode != DirectionalLight3D.ShadowMode.Parallel4Splits)
			{
				mode = DirectionalLight3D.ShadowMode.Parallel4Splits;
				split1 = 0.1f;
				split2 = 0.2f;
				split3 = 0.5f;
			}
		}
		light.DirectionalShadowMode = mode;
		light.DirectionalShadowSplit1 = split1;
		light.DirectionalShadowSplit2 = split2;
		light.DirectionalShadowSplit3 = split3;
		light.DirectionalShadowBlendSplits = blend;
	}
}
