using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class HealthBarUIController : Control, ILifecycleHandler
{
	[Export(PropertyHint.None, "")]
	public Control ReferenceBar;

	[Export(PropertyHint.None, "")]
	public Control HitPointsBar;

	[Export(PropertyHint.None, "")]
	public Control DamageIndicator;

	[Export(PropertyHint.None, "")]
	public Control SizeAnimationContainer;

	[Export(PropertyHint.None, "")]
	public Label Label;

	[Export(PropertyHint.None, "")]
	public bool IsHorizontal;

	[Export(PropertyHint.None, "")]
	public bool IsArmor;

	[Export(PropertyHint.None, "")]
	public float DamageIndicatorDuration = 0.2f;

	[Export(PropertyHint.None, "")]
	public float DamageIndicatorDelay = 1f;

	private IEntity _targetEntity;

	private ushort _lastHitPoints;

	private ushort _hitPointsAtStartOfDamage;

	private bool _isInitialized;

	private float _damageIndicatorDelay;

	private JobHandle _lerpJob;

	private JobHandle _visualJob;

	private Vector2 _initialSize;

	private Node _targetNode;

	private bool _hasLayout;

	private ushort _layoutBarValue;

	private ushort _layoutTotal;

	private ushort _layoutMax;

	private ushort _layoutDamageStart;

	private Vector2 _layoutReferenceSize;

	public void OnStart()
	{
		_initialSize = SizeAnimationContainer.Size;
	}

	private IEntity GetTargetEntity()
	{
		if (_targetEntity != null && _targetNode.IsValid())
		{
			return _targetEntity;
		}
		return Player.LocalPlayer;
	}

	public void SetTargetEntity(IEntity entity)
	{
		if (_targetEntity != entity && (_targetEntity != null || entity != Player.LocalPlayer))
		{
			_targetEntity = entity;
			_targetNode = entity as Node;
			_lastHitPoints = GetTotalHealth();
			_hitPointsAtStartOfDamage = _lastHitPoints;
			_damageIndicatorDelay = 0f;
			if (IsArmor)
			{
				bool show = GetTargetEntity().PlayerHealthComponent.ArmorValue > 0;
				base.Visible = show;
				Job.Cancel(ref _visualJob);
			}
			StopLerpJob();
		}
	}

	private void SetTextureRectProgress(Control mask, ushort fromHitPoints, ushort toHitPoints, ushort maxHealth, Vector2 referenceSize)
	{
		float normalizedFrom = Mathf.Clamp((float)(int)fromHitPoints / (float)(int)maxHealth, 0f, 1f);
		float normalizedTo = Mathf.Clamp((float)(int)toHitPoints / (float)(int)maxHealth, 0f, 1f);
		if (IsHorizontal)
		{
			mask.Size = new Vector2(referenceSize.X * (normalizedTo - normalizedFrom), mask.Size.Y);
			mask.Position = new Vector2(referenceSize.X * normalizedFrom, mask.Position.Y);
		}
		else
		{
			mask.Size = new Vector2(mask.Size.X, referenceSize.Y * (normalizedTo - normalizedFrom));
			mask.Position = new Vector2(mask.Position.X, referenceSize.Y * (1f - normalizedFrom) - mask.Size.Y);
		}
		Control obj = (Control)mask.GetChild(0);
		obj.Size = referenceSize;
		obj.Position = -mask.Position;
	}

	private void StopLerpJob()
	{
		Job.Cancel(ref _lerpJob);
	}

	[DebugAction("Player")]
	public void AddHealth()
	{
		GetTargetEntity().HitPointsComponent.Heal(10);
	}

	[DebugAction("Player")]
	public void AddDamage()
	{
		GetTargetEntity().HitPointsComponent.TakeDamage(10);
	}

	[DebugAction("Player")]
	public void AddDamageBig()
	{
		GetTargetEntity().HitPointsComponent.TakeDamage(90);
	}

	public override void _Process(double delta)
	{
		if (!Player.LocalPlayer.IsValid())
		{
			return;
		}
		IEntity target = GetTargetEntity();
		if (!target.HitPointsComponent.IsValid() || (IsArmor && !target.PlayerHealthComponent.IsValid()))
		{
			return;
		}
		if (!_isInitialized && GetTargetEntity().IsEntityValid())
		{
			_lastHitPoints = GetTotalHealth();
			_isInitialized = true;
		}
		if (_lastHitPoints != GetTotalHealth())
		{
			if (_damageIndicatorDelay == 0f || _hitPointsAtStartOfDamage < _lastHitPoints)
			{
				_hitPointsAtStartOfDamage = _lastHitPoints;
			}
			StopLerpJob();
			_damageIndicatorDelay = DamageIndicatorDelay;
			_lastHitPoints = GetTotalHealth();
		}
		if (IsArmor)
		{
			ushort armor = GetTargetEntity().PlayerHealthComponent.ArmorValue;
			if (armor > 0 && !base.Visible)
			{
				base.Visible = true;
				base.Modulate = Colors.Transparent;
				Job.Cancel(ref _visualJob);
				_visualJob = LerpJob.Create(delegate(LerpJob j, float p)
				{
					if (this.IsValid())
					{
						base.Modulate = new Color(1f, 1f, 1f, p);
					}
				}, null, 0.20000000298023224);
			}
			else if (armor == 0 && base.Visible && !_visualJob.IsInQueue() && _damageIndicatorDelay <= 0f)
			{
				Job.Cancel(ref _visualJob);
				_visualJob = LerpJob.Create(delegate(LerpJob j, float p)
				{
					if (this.IsValid())
					{
						base.Modulate = new Color(1f, 1f, 1f, 1f - p);
					}
				}, delegate
				{
					base.Visible = false;
				}, 0.20000000298023224);
			}
		}
		if (_damageIndicatorDelay > 0f)
		{
			_damageIndicatorDelay -= (float)delta;
			if (_damageIndicatorDelay <= 0f)
			{
				_damageIndicatorDelay = 0f;
				ushort start = _hitPointsAtStartOfDamage;
				StopLerpJob();
				_lerpJob = LerpJob.Create(delegate(LerpJob j, float d)
				{
					if (this.IsValid())
					{
						_hitPointsAtStartOfDamage = (ushort)Mathf.Lerp((int)start, (int)_lastHitPoints, d);
					}
				}, delegate
				{
					if (this.IsValid())
					{
						_lerpJob = JobHandle.Invalid;
					}
				}, DamageIndicatorDuration);
			}
		}
		IEntity entity = GetTargetEntity();
		ushort barValue = (IsArmor ? entity.PlayerHealthComponent.ArmorValue : entity.HitPointsComponent.GetHitPoints());
		ushort total = GetTotalHealth();
		ushort max = GetMaxHealth();
		Vector2 referenceSize = ReferenceBar.Size;
		if (!_hasLayout || barValue != _layoutBarValue || total != _layoutTotal || max != _layoutMax || _hitPointsAtStartOfDamage != _layoutDamageStart || !(referenceSize == _layoutReferenceSize))
		{
			_hasLayout = true;
			_layoutBarValue = barValue;
			_layoutTotal = total;
			_layoutMax = max;
			_layoutDamageStart = _hitPointsAtStartOfDamage;
			_layoutReferenceSize = referenceSize;
			SetTextureRectProgress(HitPointsBar, 0, barValue, max, referenceSize);
			SetTextureRectProgress(DamageIndicator, total, _hitPointsAtStartOfDamage, max, referenceSize);
		}
	}

	private ushort GetTotalHealth()
	{
		HitPointsComponent hitpoints = GetTargetEntity().HitPointsComponent;
		if (!hitpoints.IsValid())
		{
			return _lastHitPoints;
		}
		if (GetTargetEntity().PlayerHealthComponent.IsValid())
		{
			if (IsArmor)
			{
				return GetTargetEntity().PlayerHealthComponent.ArmorValue;
			}
			return hitpoints.GetHitPoints();
		}
		return hitpoints.GetHitPoints();
	}

	private ushort GetMaxHealth()
	{
		HitPointsComponent hitpoints = GetTargetEntity().HitPointsComponent;
		_ = GetTargetEntity().PlayerHealthComponent;
		if (GetTargetEntity().PlayerHealthComponent.IsValid())
		{
			if (IsArmor)
			{
				return GetTargetEntity().PlayerHealthComponent.MaxArmor;
			}
			return hitpoints.MaxHitPoints;
		}
		return hitpoints.MaxHitPoints;
	}

	public void AnimateSize(float from, float to, float duration)
	{
		SizeAnimationContainer.Size = _initialSize;
		Vector2 size = _initialSize;
		SizeAnimationContainer.Size = new Vector2(from, size.Y);
		LerpJob.Create(delegate(LerpJob j, float p)
		{
			if (this.IsValid())
			{
				float x = Mathf.Lerp(from, to, p);
				SizeAnimationContainer.SetCustomMinimumSize(new Vector2(x, size.Y));
			}
		}, null, duration);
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
