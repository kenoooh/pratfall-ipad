using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class LocalizedTabBar : TabBar, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public LocalizedString[] TabTitles;

	public void OnEnterTree()
	{
		LocalizationManager.OnLocalChanged += OnLocalChanged;
		base.TabClicked += OnTabClicked;
	}

	private void OnTabClicked(long tab)
	{
		UISoundManager.Instance.Play(UISoundType.Click);
	}

	public void OnExitTree()
	{
		LocalizationManager.OnLocalChanged -= OnLocalChanged;
		base.TabClicked -= OnTabClicked;
	}

	private void OnLocalChanged(string locale)
	{
		if (this.IsValid())
		{
			for (int i = 0; i < TabTitles.Length; i++)
			{
				SetTabTitle(i, TabTitles[i].GetLocalizedValue());
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
