using System;
using System.Collections.Generic;
using Godot;

public partial class ToastUIController : Node
{
	public static ToastUIController Instance;

	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public CanvasLayer RootLayer;

	[Export(PropertyHint.None, "")]
	public Control RootNode;

	[Export(PropertyHint.None, "")]
	public Control ToastControl;

	[Export(PropertyHint.None, "")]
	public RichTextLabel MessageLabel;

	[Export(PropertyHint.None, "")]
	public AudioStreamPlayer ToastSoundPlayer;

	[Export(PropertyHint.None, "")]
	public Control PriceControl;

	[Export(PropertyHint.None, "")]
	public RichTextLabel PriceLabel;

	[Export(PropertyHint.None, "")]
	public TextureRect PriceIcon;

	[ExportGroup("Settings", "")]
	[Export(PropertyHint.None, "")]
	public double MessageDuration = 3.0;

	[ExportGroup("Animation", "")]
	[Export(PropertyHint.None, "")]
	public float AnimationDuration = 1f;

	[Export(PropertyHint.None, "")]
	public float AnimationDelay = 0.5f;

	private readonly Queue<(string, double, bool)> _messages = new Queue<(string, double, bool)>();

	private bool _isShowing;

	private double _currentDuration;

	private double _passedTime;

	private float _slideDistance;

	private float _originalPositionY;

	private float _targetPositionY;

	private JobHandle _animationJob;

	private JobHandle _priceAnimationJob;

	public override void _Ready()
	{
		base._Ready();
		Instance = this;
		_slideDistance = RootNode.Size.Y + RootNode.Position.Y;
		_originalPositionY = RootNode.Position.Y;
		ToastControl.Visible = false;
		SetProcess(enable: false);
	}

	public override void _Process(double delta)
	{
		if (_isShowing)
		{
			_passedTime += delta;
			if (_passedTime >= _currentDuration)
			{
				ShowNextMessage();
			}
		}
	}

	public void Show(string message, double duration = -1.0, bool playSound = true)
	{
		_messages.Enqueue((message, duration, playSound));
		if (!_isShowing)
		{
			ShowNextMessage();
		}
	}

	public void ShowPrice(string price, double duration = 5.0)
	{
		PriceControl.Visible = true;
		PriceLabel.Text = price;
		Job.Cancel(ref _priceAnimationJob);
		_priceAnimationJob = WaitJob.Create(delegate
		{
			if (this.IsValid())
			{
				PriceControl.Visible = false;
			}
		}, duration);
	}

	private void ShowNextMessage()
	{
		if (_isShowing)
		{
			TriggerAnimation(_originalPositionY, _originalPositionY - _slideDistance, delegate
			{
				_isShowing = false;
				ToastControl.Visible = false;
				ShowNextMessage();
			});
			SetProcess(enable: false);
		}
		else if (_messages.Count != 0)
		{
			_isShowing = true;
			_passedTime = 0.0;
			(string, double, bool) item = _messages.Dequeue();
			MessageLabel.Text = item.Item1;
			ToastControl.Visible = true;
			_currentDuration = item.Item2;
			if (_currentDuration <= 0.0)
			{
				_currentDuration = MessageDuration;
			}
			if (item.Item3)
			{
				ToastSoundPlayer.Play();
			}
			TriggerAnimation(_originalPositionY - _slideDistance, _originalPositionY, delegate
			{
				SetProcess(enable: true);
			});
		}
	}

	private void TriggerAnimation(float startPositionY, float targetPositionY, Action onComplete = null)
	{
		RootNode.Position = new Vector2(RootNode.Position.X, startPositionY);
		_targetPositionY = targetPositionY;
		Job.Cancel(ref _animationJob);
		double passedTime = 0.0;
		_animationJob = Job.Create(delegate(JobHandle job, double delta)
		{
			passedTime += delta;
			double weight = Mathf.Clamp(passedTime / (double)AnimationDuration, 0.0, 1.0);
			float y = (float)Mathf.Lerp(startPositionY, _targetPositionY, weight);
			RootNode.Position = new Vector2(RootNode.Position.X, y);
			if (passedTime >= (double)(AnimationDuration + AnimationDelay))
			{
				Job.Complete(ref job);
				onComplete?.Invoke();
			}
		});
	}

	[DebugAction("Toast")]
	private void TriggerTestToast()
	{
		Show("Test Toast", 5.0);
	}
}
