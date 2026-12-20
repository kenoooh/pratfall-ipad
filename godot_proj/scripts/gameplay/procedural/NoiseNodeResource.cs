using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

[Tool]
public partial class NoiseNodeResource : Resource
{
	private Godot.Collections.Dictionary<int, NoiseNodeResource> _cachedInputs = new Godot.Collections.Dictionary<int, NoiseNodeResource>();

	protected int Seed;

	[BruteNative]
	protected NoiseNodeResource[] cachedNodes;

	private ImageTexture _imageTexture;

	private TextureRect _textureRect;

	private List<Image> _images = new List<Image>();

	private int _currentIndex;

	private int _samples = 1;

	private float _currentDelay;

	private float _changeSpeed = 0.2f;

	private static Color[] ColorArray = new Color[7]
	{
		Colors.White,
		Colors.Red,
		Colors.Green,
		Colors.Blue,
		Colors.Yellow,
		Colors.Magenta,
		Colors.Cyan
	};

	[Export(PropertyHint.None, "")]
	public string TypeName { get; set; } = "Generator";

	[Export(PropertyHint.None, "")]
	public Vector2 Position { get; set; } = Vector2.Zero;

	[Export(PropertyHint.None, "")]
	public Godot.Collections.Dictionary<string, Variant> Properties { get; set; } = new Godot.Collections.Dictionary<string, Variant>();

	[Export(PropertyHint.None, "")]
	public string Id { get; set; } = Guid.NewGuid().ToString();

	protected virtual int GetInputCount()
	{
		return 0;
	}

	public virtual void SetupGraphNode(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		node.CustomMinimumSize = new Vector2(256f, 256f);
	}

	public virtual (float, float) GetValue2D(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		return (0f, 0f);
	}

	public virtual (float, float) GetValue3D(NoiseGraphResource noiseGraph, float x, float y, float z, float yBiomeOffset)
	{
		return (0f, 0f);
	}

	protected void AddPinSpacer(GraphNode node)
	{
		Control control2 = new Control();
		control2.CustomMinimumSize = new Vector2(40f, 40f);
		node.AddChild(control2, forceReadableName: false, Node.InternalMode.Disabled);
	}

	private void GetInputNodes(NoiseGraphResource noiseGraph, List<NoiseNodeResource> nodes)
	{
		nodes.Add(this);
		for (int i = 0; i < GetInputCount(); i++)
		{
			NoiseNodeResource node = noiseGraph.GetConnectedNodeInput(Id, i);
			if (node != null && !nodes.Contains(node))
			{
				nodes.Add(node);
				node.GetInputNodes(noiseGraph, nodes);
			}
		}
	}

	public virtual void CacheNodesWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		List<NoiseNodeResource> nodes = new List<NoiseNodeResource>();
		GetInputNodes(noiseGraph, nodes);
		foreach (NoiseNodeResource item in nodes)
		{
			item.InternalCacheWithSeed(noiseGraph, seed);
		}
	}

	protected virtual void InternalCacheWithSeed(NoiseGraphResource noiseGraph, int seed)
	{
		cachedNodes = new NoiseNodeResource[GetInputCount()];
		for (int i = 0; i < GetInputCount(); i++)
		{
			cachedNodes[i] = noiseGraph.GetConnectedNodeInput(Id, i);
		}
		_cachedInputs.Clear();
		Seed = seed;
	}

	protected (float, float) GetValue3DOfInputIndex(NoiseGraphResource noiseGraph, int index, float x, float y, float z, float yBiomeOffset, float defaultValue = 0f)
	{
		return cachedNodes[index]?.GetValue3D(noiseGraph, x, y, z, yBiomeOffset) ?? (defaultValue, defaultValue);
	}

	protected virtual Color GetColorForPosition(NoiseGraphResource noiseGraph, float x, float y, float z)
	{
		(float, float) value2D = GetValue2D(noiseGraph, x, y, z);
		float value = value2D.Item1;
		float mat = value2D.Item2;
		value = Mathf.Remap(value, 0f, 1f, 0f, 1f);
		return Colors.Black.Lerp(ColorArray[(int)Mathf.Abs(mat) % ColorArray.Length], value);
	}

	public void Update(double delta)
	{
	}

	public void AddTextureSampled(GraphNode node, GraphEdit graph, NoiseGraphResource noiseGraph, int seed)
	{
		_images.Clear();
		for (int i = 0; i < _samples; i++)
		{
			Image image = GenerateNoiseImage(noiseGraph, seed, i);
			_images.Add(image);
		}
		_imageTexture = ImageTexture.CreateFromImage(_images[0]);
		_imageTexture.SetSizeOverride(new Vector2I(256, 256));
		_textureRect = new TextureRect();
		_textureRect.Texture = _imageTexture;
		_textureRect.Size = new Vector2(256f, 256f);
		_textureRect.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
		node.AddChild(_textureRect, forceReadableName: false, Node.InternalMode.Disabled);
	}

	public Image GenerateNoiseImage(NoiseGraphResource noiseGraph, int seed, int z)
	{
		Image image = Image.CreateEmpty(64, 64, useMipmaps: false, Image.Format.Rgba8);
		int size = 64;
		CacheNodesWithSeed(noiseGraph, seed);
		for (int x = 0; x < image.GetWidth(); x++)
		{
			for (int y = 0; y < image.GetHeight(); y++)
			{
				float x2 = Mathf.Remap(x, 0f, image.GetWidth(), 0f, size);
				float y2 = Mathf.Remap(y, 0f, image.GetWidth(), 0f, size);
				Color color = GetColorForPosition(noiseGraph, x2, y2, z);
				image.SetPixel(x, y, color);
			}
		}
		return image;
	}
}
