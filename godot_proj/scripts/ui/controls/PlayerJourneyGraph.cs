using System;
using System.Collections.Generic;
using Godot;

[GlobalClass]
public partial class PlayerJourneyGraph : Control
{
	[Export(PropertyHint.None, "")]
	public float DepthToPixel = 2f;

	[Export(PropertyHint.None, "")]
	public float DurationToDraw = 5f;

	[Export(PropertyHint.None, "")]
	public bool PlayAudio = true;

	[Export(PropertyHint.None, "")]
	public bool LoadSampleData;

	[Export(PropertyHint.None, "")]
	public Control BiomeBackgroundParent;

	[Export(PropertyHint.None, "")]
	public ScrollContainer ScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control ScrollTargetWindow;

	[Export(PropertyHint.None, "")]
	public Control ScrollContent;

	[Export(PropertyHint.None, "")]
	public Label DepthText;

	[Export(PropertyHint.None, "")]
	public Control DepthMeterControl;

	[Export(PropertyHint.None, "")]
	public PackedScene PlayerFaceScene;

	[Export(PropertyHint.None, "")]
	public PackedScene DeathMarkerScene;

	[Export(PropertyHint.None, "")]
	public PackedScene BiomeMarkerScene;

	[Export(PropertyHint.None, "")]
	public TextureRect GrassTexture;

	[Export(PropertyHint.None, "")]
	public float DeathSlowDownTimespanBefore = 0.01f;

	[Export(PropertyHint.None, "")]
	public float DeathSlowDownTimespanAfter = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathSound;

	[Export(PropertyHint.None, "")]
	public AudioClip FlagpoleSound;

	[Export(PropertyHint.None, "")]
	public Curve SlowdownCurve;

	[Export(PropertyHint.None, "")]
	public float DistanceToBiomeMarker = 20f;

	[Export(PropertyHint.None, "")]
	public BiomeMarkerControl StartBiomeMarker;

	[Export(PropertyHint.None, "")]
	public Control DepthBarControl;

	[Export(PropertyHint.None, "")]
	public BiomeConfig EndBiomeConfig;

	[Export(PropertyHint.None, "")]
	public float EndBiomeDepthScale = 5f;

	public Action<float> OnDepthChanged;

	private Action _onComplete;

	private bool _isActive;

	private readonly Dictionary<Player, List<List<(Vector4, bool)>>> _playerPositions = new Dictionary<Player, List<List<(Vector4, bool)>>>();

	private readonly Dictionary<Player, Control> _playerFaces = new Dictionary<Player, Control>();

	private readonly Dictionary<float, (TextureRect, BiomeConfig)> _biomeBackgrounds = new Dictionary<float, (TextureRect, BiomeConfig)>();

	private readonly Dictionary<BiomeDepthMapping, BiomeMarkerControl> _biomeMarkers = new Dictionary<BiomeDepthMapping, BiomeMarkerControl>();

	private float _currentTime;

	private float _targetTime;

	private float _maxTime;

	private readonly List<Control> _deathMarkers = new List<Control>();

	private int _endBiomeDepthInPixels = -1;

	private readonly List<Vector2> _line = new List<Vector2>(64);

	private Vector2[] _lineBuffer = new Vector2[1024];

	public override void _EnterTree()
	{
		base._EnterTree();
		LoadSampleData = false;
	}

	private void Reset()
	{
		_onComplete = null;
		_playerPositions.Clear();
		_currentTime = 0f;
		_targetTime = 0f;
		_maxTime = 0f;
		_endBiomeDepthInPixels = -1;
		ClearPlayerFaces();
		foreach (Control deathMarker in _deathMarkers)
		{
			deathMarker.QueueFree();
		}
		_deathMarkers.Clear();
		ClearBiomeBackgrounds();
		ClearBiomeMarkers();
	}

	private void ClearBiomeBackgrounds()
	{
		foreach (KeyValuePair<float, (TextureRect, BiomeConfig)> biomeBackground2 in _biomeBackgrounds)
		{
			biomeBackground2.Value.Item1.QueueFree();
		}
		_biomeBackgrounds.Clear();
	}

	private void ClearBiomeMarkers()
	{
		foreach (KeyValuePair<BiomeDepthMapping, BiomeMarkerControl> biomeMarker in _biomeMarkers)
		{
			biomeMarker.Value.QueueFree();
		}
		_biomeMarkers.Clear();
	}

	private void ClearPlayerFaces()
	{
		foreach (KeyValuePair<Player, Control> playerFace in _playerFaces)
		{
			playerFace.Value.QueueFree();
		}
		_playerFaces.Clear();
	}

	public void Load(Action onComplete = null)
	{
		Reset();
		_isActive = true;
		_currentTime = 0f;
		_onComplete = onComplete;
		if (!LoadSampleData)
		{
			foreach (Player player in PlayerManager.Instance.GetAllPlayer())
			{
				List<List<(Vector4, bool)>> graph = player.PlayerJourneyRecordComponent.PositionsGraphs;
				_playerPositions.Add(player, graph);
				_maxTime = Mathf.Max(_maxTime, player.PlayerJourneyRecordComponent.GetTotalTime());
			}
		}
		else
		{
			int points = 200;
			foreach (Player player2 in PlayerManager.Instance.GetAllPlayer())
			{
				Vector3 pos = Vector3.Zero;
				Vector3 dir = Vector3.Down;
				List<List<(Vector4, bool)>> graph2 = new List<List<(Vector4, bool)>>();
				graph2.Add(new List<(Vector4, bool)>());
				float time = 0f;
				for (int j = 0; j < points; j++)
				{
					(Vector4, bool) item = (new Vector4(pos.X, pos.Y, pos.Z, time), false);
					graph2[graph2.Count - 1].Add(item);
					pos += dir * 15f;
					time += 5f;
					if (GD.RandRange(0, 100) < 5)
					{
						for (int k = 0; k < 5; k++)
						{
							(Vector4, bool) item2 = (new Vector4(pos.X, pos.Y, pos.Z, time), true);
							graph2[graph2.Count - 1].Add(item2);
							pos += dir * 15f;
							time += 5f;
						}
						Vector3 randomDir2 = Vector3.Zero;
						randomDir2.X = GD.RandRange(-1, 1);
						randomDir2.Y = GD.RandRange(-1, 0);
						randomDir2.Z = GD.RandRange(-1, 1);
						randomDir2 = randomDir2.Normalized();
						pos += randomDir2 * 30f;
						graph2.Add(new List<(Vector4, bool)>());
					}
					Vector3 randomDir3 = Vector3.Zero;
					randomDir3.X = GD.RandRange(-1, 1);
					randomDir3.Y = GD.RandRange(-1, 0);
					randomDir3.Z = GD.RandRange(-1, 1);
					randomDir3 = randomDir3.Normalized();
					dir = (dir + randomDir3 * 4f).Normalized();
				}
				_playerPositions.Add(player2, graph2);
				_maxTime = Mathf.Max(_maxTime, time);
			}
		}
		DeferredManager.Instance.Schedule(delegate
		{
			SetupBiomeMarkers();
			SetupPlayerFaces();
			SetupBiomeBackgrounds();
		});
	}

	private void SetupBiomeMarkers()
	{
		ClearBiomeMarkers();
		BiomeDepthMapping[] biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		foreach (BiomeDepthMapping instanceBiomeConfigDepth in biomeConfigDepths)
		{
			if (instanceBiomeConfigDepth.Biome == EndBiomeConfig)
			{
				_endBiomeDepthInPixels = (int)((float)instanceBiomeConfigDepth.MinWorldDepth * DepthToPixel + GrassTexture.Size.Y);
			}
		}
		List<Node> biomeFlags = NodeInstanceRegistry.Instance.GetInstances(typeof(BiomeFlagPoleComponent));
		biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		foreach (BiomeDepthMapping instanceBiomeConfigDepth2 in biomeConfigDepths)
		{
			foreach (Node biomeFlag in biomeFlags)
			{
				if (((BiomeFlagPoleComponent)biomeFlag).BiomeDepthMapping == instanceBiomeConfigDepth2)
				{
					Vector3 pos = ((Node3D)biomeFlag).GlobalPosition;
					BiomeMarkerControl biomeMarker = (BiomeMarkerControl)BiomeMarkerScene.Instantiate(PackedScene.GenEditState.Disabled);
					biomeMarker.Position = ConvertPlayerPositionToCanvasPosition(pos) - biomeMarker.PivotOffset;
					ScrollContent.AddChild(biomeMarker, forceReadableName: false, InternalMode.Disabled);
					biomeMarker.IconGray.Visible = true;
					biomeMarker.IconColor.Visible = false;
					biomeMarker.IconColor.Texture = ((BiomeFlagPoleComponent)biomeFlag).FlagPoleIcon;
					biomeMarker.IconGray.Texture = biomeMarker.IconColor.Texture;
					biomeMarker.HasBounced = false;
					biomeMarker.WorldPosition = pos;
					biomeMarker.IsYarnBall = instanceBiomeConfigDepth2.Biome == EndBiomeConfig;
					_biomeMarkers[instanceBiomeConfigDepth2] = biomeMarker;
				}
			}
		}
		BounceBiomeMarker(StartBiomeMarker);
	}

	private void SetupPlayerFaces()
	{
		ClearPlayerFaces();
		foreach (Player player in PlayerManager.Instance.GetAllPlayer())
		{
			PlayerFaceControl playerFace = (PlayerFaceControl)PlayerFaceScene.Instantiate(PackedScene.GenEditState.Disabled);
			playerFace.Position = ConvertPlayerPositionToCanvasPosition(new Vector3(0f, 0f, 0f)) - playerFace.PivotOffset;
			playerFace.Icon.Modulate = player.GetColor();
			Helper.GetChildOfTypeRecursive<Label>(playerFace).Text = player.GetPlayerName();
			_playerFaces.Add(player, playerFace);
			ScrollContent.AddChild(playerFace, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void SetupBiomeBackgrounds()
	{
		ClearBiomeBackgrounds();
		CustomGameSettingsBiomeLength biomeLength = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		float totalHeight = 0f;
		BiomeDepthMapping[] biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		foreach (BiomeDepthMapping instanceBiomeConfigDepth in biomeConfigDepths)
		{
			TextureRect rect = new TextureRect();
			rect.StretchMode = TextureRect.StretchModeEnum.Tile;
			rect.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
			float height = (float)(instanceBiomeConfigDepth.MaxWorldDepth - instanceBiomeConfigDepth.MinWorldDepth) * DepthToPixel;
			if (biomeLength == CustomGameSettingsBiomeLength.Infinite)
			{
				height = 600f * DepthToPixel;
				foreach (Player player in PlayerManager.Instance.GetAllPlayer())
				{
					if (player.IsValid() && player.DepthScoreComponent.IsValid())
					{
						height = Mathf.Max(height, player.DepthScoreComponent.MaxDepth * DepthToPixel + 1000f);
					}
				}
			}
			if (instanceBiomeConfigDepth.Biome == EndBiomeConfig)
			{
				height *= EndBiomeDepthScale;
			}
			rect.CustomMinimumSize = new Vector2(0f, height);
			rect.Texture = instanceBiomeConfigDepth.Biome.BackgroundTexture;
			rect.SelfModulate = instanceBiomeConfigDepth.Biome.BackgroundTextureColor;
			BiomeBackgroundParent.AddChild(rect, forceReadableName: false, InternalMode.Disabled);
			_biomeBackgrounds.Add(instanceBiomeConfigDepth.MinWorldDepth, (rect, instanceBiomeConfigDepth.Biome));
			totalHeight += height;
			if (biomeLength == CustomGameSettingsBiomeLength.Infinite)
			{
				break;
			}
		}
		totalHeight = Mathf.Max(totalHeight, ScrollContainer.Size.Y);
		ScrollContent.CustomMinimumSize = new Vector2(0f, totalHeight);
	}

	private float GetTimeScaleForTime(float time)
	{
		float timeSpanBefore = _maxTime / DurationToDraw * DeathSlowDownTimespanBefore;
		float timeSpanAfter = _maxTime / DurationToDraw * DeathSlowDownTimespanAfter;
		float targetTime = Mathf.Clamp(time / DurationToDraw, 0f, 1f) * _maxTime;
		foreach (KeyValuePair<Player, List<List<(Vector4, bool)>>> playerPosition2 in _playerPositions)
		{
			foreach (List<(Vector4, bool)> item in playerPosition2.Value)
			{
				foreach (var pos in item)
				{
					if (pos.Item2)
					{
						if (pos.Item1.W > targetTime - timeSpanAfter && pos.Item1.W <= targetTime + timeSpanBefore)
						{
							float p = (targetTime + timeSpanBefore - pos.Item1.W) / (timeSpanBefore + timeSpanAfter);
							return SlowdownCurve.Sample(Mathf.Clamp(p, 0f, 1f));
						}
						break;
					}
				}
			}
		}
		return 1f;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (!_isActive)
		{
			return;
		}
		if (_currentTime < DurationToDraw)
		{
			_currentTime += (float)delta * GetTimeScaleForTime(_currentTime);
			float nextTime = Mathf.Clamp(_currentTime / DurationToDraw, 0f, 1f) * _maxTime;
			if (!_targetTime.ApproximatelyEqual(nextTime))
			{
				float oldTime = _targetTime;
				_targetTime = nextTime;
				CheckForDeathMarkers(oldTime, _targetTime);
				QueueRedraw();
			}
		}
		else
		{
			_isActive = false;
			_currentTime = 0f;
			_onComplete?.Invoke();
		}
	}

	private void CheckForDeathMarkers(float oldTargetTime, float targetTime)
	{
		foreach (KeyValuePair<Player, List<List<(Vector4, bool)>>> playerPosition in _playerPositions)
		{
			foreach (List<(Vector4, bool)> graph in playerPosition.Value)
			{
				for (int i = 0; i < graph.Count; i++)
				{
					if (!graph[i].Item2)
					{
						continue;
					}
					(Vector4, bool) lastPos = graph[i];
					if (lastPos.Item1.W > oldTargetTime && lastPos.Item1.W <= targetTime)
					{
						PlayerFaceControl deathMarker = (PlayerFaceControl)DeathMarkerScene.Instantiate(PackedScene.GenEditState.Disabled);
						deathMarker.Icon.Modulate = playerPosition.Key.GetColor();
						deathMarker.Position = ConvertPlayerPositionToCanvasPosition(new Vector3(lastPos.Item1.X, lastPos.Item1.Y, lastPos.Item1.Z)) - deathMarker.PivotOffset;
						ScrollContent.AddChild(deathMarker, forceReadableName: false, InternalMode.Disabled);
						_deathMarkers.Add(deathMarker);
						BounceControl(deathMarker, 0.1f, 0.4f, Colors.Red);
						if (PlayAudio)
						{
							DeathSound.Play();
						}
					}
					break;
				}
			}
		}
	}

	private void BounceControl(Control control, float bounceTimeIn, float bounceTimeOut, Color color)
	{
		TaskQueue tasks = new TaskQueue();
		tasks.Add(CommonTasks.Combine(new Func<double, bool>[2]
		{
			CommonTasks.Scale(control, new Vector2(1f, 1f), new Vector2(1.5f, 1.5f), bounceTimeIn),
			CommonTasks.FadeColor(control, Colors.White, color, bounceTimeIn)
		}));
		tasks.Add(CommonTasks.Combine(new Func<double, bool>[2]
		{
			CommonTasks.Scale(control, new Vector2(1.5f, 1.5f), new Vector2(1f, 1f), bounceTimeOut),
			CommonTasks.FadeColor(control, color, Colors.White, bounceTimeOut)
		}));
	}

	private void BounceBiomeMarker(BiomeMarkerControl biomeMarkerControl)
	{
		biomeMarkerControl.HasBounced = true;
		biomeMarkerControl.IconColor.Visible = true;
		biomeMarkerControl.IconGray.Visible = false;
		BounceControl(biomeMarkerControl, 0.1f, 0.4f, Colors.White);
		if (PlayAudio)
		{
			FlagpoleSound.Play();
		}
	}

	public override void _Draw()
	{
		base._Draw();
		float maxCurrentDepth = 0f;
		foreach (KeyValuePair<Player, List<List<(Vector4, bool)>>> playerPosition in _playerPositions)
		{
			Vector2 lastPosition = Vector2.Zero;
			float lastDepth = 0f;
			bool hasFirstPosition = false;
			foreach (List<(Vector4, bool)> graph in playerPosition.Value)
			{
				if (graph.Count == 0)
				{
					continue;
				}
				_line.Clear();
				Vector2 pScreen0 = ConvertPlayerPositionToCanvasPosition(new Vector3(graph[0].Item1.X, graph[0].Item1.Y, graph[0].Item1.Z));
				_line.Add(pScreen0);
				bool hasCurrentPlayer = false;
				for (int i = 1; i < graph.Count; i++)
				{
					Vector4 p0 = graph[i].Item1;
					if (p0.W > _targetTime)
					{
						if (hasCurrentPlayer)
						{
							float t = p0.W - graph[i - 1].Item1.W;
							float p1 = _targetTime - graph[i - 1].Item1.W;
							Vector4 pos = graph[i - 1].Item1.Lerp(p0, p1 / t);
							lastPosition = ConvertPlayerPositionToCanvasPosition(new Vector3(pos.X, pos.Y, pos.Z));
							lastDepth = 0f - pos.Y;
						}
						break;
					}
					Vector2 pScreen1 = ConvertPlayerPositionToCanvasPosition(new Vector3(p0.X, p0.Y, p0.Z));
					bool skipAdd = false;
					if (_line.Count > 0)
					{
						List<Vector2> line = _line;
						if (line[line.Count - 1].DistanceSquaredTo(pScreen1) < 0.25f)
						{
							skipAdd = true;
						}
					}
					if (!skipAdd)
					{
						_line.Add(pScreen1);
					}
					lastPosition = pScreen1;
					lastDepth = 0f - p0.Y;
					hasFirstPosition = true;
					hasCurrentPlayer = true;
				}
				if (_line.Count > 1)
				{
					Span<Vector2> lineSpan = GetLineBuffer(_line).AsSpan(0, _line.Count);
					DrawPolyline(lineSpan, new Color(0f, 0f, 0f), 8f, antialiased: true);
					DrawPolyline(lineSpan, playerPosition.Key.GetColor(), 4f, antialiased: true);
				}
			}
			maxCurrentDepth = Mathf.Max(maxCurrentDepth, lastDepth);
			OnDepthChanged?.Invoke(maxCurrentDepth);
			if (hasFirstPosition && _playerFaces.ContainsKey(playerPosition.Key))
			{
				_playerFaces[playerPosition.Key].Position = lastPosition - _playerFaces[playerPosition.Key].PivotOffset;
			}
			foreach (KeyValuePair<Player, Control> playerFace in _playerFaces)
			{
				foreach (KeyValuePair<BiomeDepthMapping, BiomeMarkerControl> biomeMarkerControl in _biomeMarkers)
				{
					if (!biomeMarkerControl.Value.HasBounced)
					{
						float distance = 0f;
						distance = ((!biomeMarkerControl.Value.IsYarnBall) ? biomeMarkerControl.Value.Position.DistanceSquaredTo(playerFace.Value.Position) : ((biomeMarkerControl.Value.Position.Y - playerFace.Value.Position.Y) * (biomeMarkerControl.Value.Position.Y - playerFace.Value.Position.Y)));
						if (distance < DistanceToBiomeMarker * DistanceToBiomeMarker)
						{
							BounceBiomeMarker(biomeMarkerControl.Value);
						}
					}
				}
			}
		}
		ScrollTargetWindow.Position = ConvertPlayerPositionToCanvasPositionWithOffset(ScrollTargetWindow.Position.X, maxCurrentDepth, 0f - ScrollTargetWindow.PivotOffset.Y);
		DepthMeterControl.Position = ConvertPlayerPositionToCanvasPositionWithOffset(DepthMeterControl.Position.X, maxCurrentDepth, 0f - DepthMeterControl.PivotOffset.Y);
		DepthBarControl.Size = new Vector2(DepthBarControl.Size.X, maxCurrentDepth * DepthToPixel + GrassTexture.Size.Y);
		int roundedDepth = Helper.ConvertMetersToUserUnits(maxCurrentDepth);
		if (SettingsManager.Current.General.UseMetricUnits)
		{
			DepthText.Text = $"{roundedDepth}m";
		}
		else
		{
			DepthText.Text = $"{roundedDepth}ft";
		}
		ScrollContainer.EnsureControlVisible(ScrollTargetWindow);
	}

	private Vector2 ConvertPlayerPositionToCanvasPositionWithOffset(float x, float depth, float yOffset)
	{
		Vector2 position = new Vector2(x, depth * DepthToPixel);
		position.Y += GrassTexture.Size.Y;
		if (_endBiomeDepthInPixels != -1 && position.Y > (float)_endBiomeDepthInPixels)
		{
			position.Y = (position.Y - (float)_endBiomeDepthInPixels) * EndBiomeDepthScale + (float)_endBiomeDepthInPixels;
		}
		position.Y += yOffset;
		return position;
	}

	private Vector2 ConvertPlayerPositionToCanvasPosition(Vector3 pos)
	{
		Vector2 position = new Vector2(pos.Z, 0f - pos.Y) * DepthToPixel;
		position.X += base.Size.X / 2f;
		position.Y += GrassTexture.Size.Y;
		if (_endBiomeDepthInPixels != -1 && position.Y > (float)_endBiomeDepthInPixels)
		{
			position.Y = (position.Y - (float)_endBiomeDepthInPixels) * EndBiomeDepthScale + (float)_endBiomeDepthInPixels;
		}
		return position;
	}

	private Vector2[] GetLineBuffer(List<Vector2> line)
	{
		if (_lineBuffer.Length < line.Count)
		{
			_lineBuffer = new Vector2[line.Count];
		}
		line.CopyTo(_lineBuffer, 0);
		return _lineBuffer;
	}
}
