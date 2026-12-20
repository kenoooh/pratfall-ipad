#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public abstract partial class OptionsContentUIViewBase : VBoxContainer
{
	[ExportGroup("Mappings", "")]
	[Export(PropertyHint.None, "")]
	public Control DefaultFocusControl;

	[ExportGroup("Fade Settings", "")]
	[Export(PropertyHint.None, "")]
	public double FadeInDuration = 0.35;

	[Export(PropertyHint.None, "")]
	public double FadeDelay = 0.05;

	[Export(PropertyHint.None, "")]
	public double FadeDelayPerRow = 0.08;

	protected List<UIControlBase> Controls;

	private List<JobHandle> _fadeJobs;

	public Control LastFocusedControl { get; set; }

	public OptionsUIViewController OptionsViewController { get; set; }

	public override void _EnterTree()
	{
		base._EnterTree();
		LocalizationManager.OnLocalChanged += OnOnLocalChanged;
	}

	public override void _Ready()
	{
		base._Ready();
		base.ProcessMode = ProcessModeEnum.Always;
		UpdateChildrenControls();
		SetAllChildrenControlAlpha(0f);
		try
		{
			UpdateText();
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public virtual void OnViewDidAppear()
	{
		if (LastFocusedControl.IsValid() && LastFocusedControl.IsVisibleInTree() && IsAncestorOf(LastFocusedControl))
		{
			LastFocusedControl.GrabFocus();
		}
		else if (DefaultFocusControl.IsValid() && DefaultFocusControl.IsVisibleInTree())
		{
			DefaultFocusControl.GrabFocus();
		}
		SetAllChildrenControlAlpha(0f);
		StartFadeIn();
	}

	public virtual void OnViewDidDisappear()
	{
		CancelAllFadeJobs();
		SetAllChildrenControlAlpha(0f);
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		LocalizationManager.OnLocalChanged -= OnOnLocalChanged;
	}

	public virtual void OnUIUpdate(double delta)
	{
	}

	private void OnOnLocalChanged(string locale)
	{
		try
		{
			UpdateText();
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
	}

	public virtual void OnGuiFocusChanged(Control node)
	{
	}

	private void StartFadeIn()
	{
		for (int i = 0; i < Controls.Count; i++)
		{
			UIControlBase target = Controls[i];
			if (!target.IsValid())
			{
				continue;
			}
			double delay = FadeDelay + FadeDelayPerRow * (double)i;
			double passedTime = 0.0 - delay;
			JobHandle fadeJob = Job.Create(delegate(JobHandle job, double delta)
			{
				passedTime += delta;
				double num = Mathf.Clamp(passedTime / FadeInDuration, 0.0, 1.0);
				if (target.IsValid())
				{
					target.SetAlpha((float)num);
				}
				if (passedTime >= FadeInDuration)
				{
					_fadeJobs.Remove(job);
					Job.Cancel(ref job);
				}
			});
			_fadeJobs.Add(fadeJob);
		}
	}

	private void CancelAllFadeJobs()
	{
		foreach (JobHandle fadeJob2 in _fadeJobs)
		{
			JobHandle fadeJob = fadeJob2;
			Job.Cancel(ref fadeJob);
		}
		_fadeJobs.Clear();
	}

	public virtual bool IsResetCategoryEnabled()
	{
		return true;
	}

	public virtual void OnResetCategory()
	{
	}

	protected virtual void UpdateText()
	{
	}

	protected virtual void UpdateChildrenControls()
	{
		Array<Node> nodes = GetChildren();
		if (Controls == null)
		{
			Controls = new List<UIControlBase>(nodes.Count);
			_fadeJobs = new List<JobHandle>(nodes.Count);
		}
		else
		{
			Controls.Clear();
			Controls.Capacity = nodes.Count;
			CancelAllFadeJobs();
			_fadeJobs.Capacity = nodes.Count;
		}
		foreach (Node item in nodes)
		{
			if (item is UIControlBase control)
			{
				Controls.Add(control);
			}
		}
	}

	private void SetAllChildrenControlAlpha(float alpha)
	{
		foreach (UIControlBase control in Controls)
		{
			control.SetAlpha(alpha);
		}
	}
}
