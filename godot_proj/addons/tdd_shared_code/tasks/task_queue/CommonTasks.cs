using System;
using Godot;

public static class CommonTasks
{
	public static Func<double, bool> Wait(double duration)
	{
		double time = 0.0;
		return delegate(double delta)
		{
			time += delta;
			return time >= duration;
		};
	}

	public static Func<double, bool> Execute(Action action)
	{
		return delegate
		{
			if (action != null)
			{
				object target = action.Target;
				if (target is GodotObject godotObject)
				{
					if (godotObject.IsValid())
					{
						action();
					}
				}
				else if (target != null)
				{
					action();
				}
			}
			return true;
		};
	}

	public static Func<double, bool> WriteToLog(object message)
	{
		return (double delta) => true;
	}

	public static Func<double, bool> FadeIn(Control control, double duration)
	{
		double time = 0.0;
		return delegate(double delta)
		{
			if (!control.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, 0.0, 1.0);
			control.Modulate = new Color(1f, 1f, 1f, (float)num);
			return time >= duration;
		};
	}

	public static Func<double, bool> FadeIn(Control control, double duration, double start)
	{
		double time = 0.0;
		return delegate(double delta)
		{
			if (!control.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, start, 1.0);
			control.Modulate = new Color(1f, 1f, 1f, (float)num);
			return time >= duration;
		};
	}

	public static Func<double, bool> FadeOut(Control control, double duration)
	{
		double time = 0.0;
		return delegate(double delta)
		{
			if (!control.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, 0.0, 1.0);
			control.Modulate = new Color(1f, 1f, 1f, 1f - (float)num);
			return time >= duration;
		};
	}

	public static Func<double, bool> FadeOut(Control control, double duration, double target)
	{
		double time = 0.0;
		return delegate(double delta)
		{
			if (!control.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, 0.0, 1.0 - target);
			control.Modulate = new Color(1f, 1f, 1f, 1f - (float)num);
			return time >= duration;
		};
	}

	public static Func<double, bool> Scale(Control control, Vector2 from, Vector2 to, double duration)
	{
		double time = 0.0;
		control.Scale = from;
		return delegate(double delta)
		{
			if (!control.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, 0.0, 1.0);
			control.Scale = from.Lerp(to, (float)num);
			return time >= duration;
		};
	}

	public static Func<double, bool> MoveCanvasLayer(CanvasLayer canvasLayer, Vector2 targetOffset, double duration)
	{
		double time = 0.0;
		Vector2 initialOffset = canvasLayer.Offset;
		return delegate(double delta)
		{
			if (!canvasLayer.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, 0.0, 1.0);
			canvasLayer.Offset = initialOffset.Lerp(targetOffset, (float)num);
			return time >= duration;
		};
	}

	public static Func<double, bool> FadeTextChange(Label label, string newText, double durationPerPhase = 0.25)
	{
		double time = 0.0;
		bool textSwitched = false;
		double totalDuration = durationPerPhase * 2.0;
		return delegate(double delta)
		{
			if (!label.IsValid())
			{
				return true;
			}
			time += delta;
			double num = time / totalDuration;
			if (num < 0.5)
			{
				float num2 = (float)(num / 0.5);
				float a = 1f - num2;
				Color modulate = label.Modulate;
				modulate.A = a;
				label.Modulate = modulate;
			}
			else
			{
				if (!textSwitched)
				{
					label.Text = newText;
					textSwitched = true;
				}
				float a2 = (float)((num - 0.5) / 0.5);
				Color modulate2 = label.Modulate;
				modulate2.A = a2;
				label.Modulate = modulate2;
			}
			return time >= totalDuration;
		};
	}

	public static Func<double, bool> Combine(Func<double, bool>[] tasks)
	{
		return delegate(double delta)
		{
			bool result = true;
			Func<double, bool>[] array = tasks;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i](delta))
				{
					result = false;
				}
			}
			return result;
		};
	}

	public static Func<double, bool> FadeColor(Control control, Color from, Color to, double duration)
	{
		double time = 0.0;
		control.Modulate = from;
		return delegate(double delta)
		{
			if (!control.IsValid())
			{
				return true;
			}
			time += delta;
			double num = Mathf.Clamp(time / duration, 0.0, 1.0);
			control.Modulate = from.Lerp(to, (float)num);
			return time >= duration;
		};
	}
}
