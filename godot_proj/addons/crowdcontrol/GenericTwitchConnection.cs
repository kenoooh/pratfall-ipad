using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class GenericTwitchConnection : Node
{
	public WebSocketClientThreaded webSocket;

	private double _effectDelay = 1.0;

	protected string gameId;

	private double _currentEffectDelay;

	protected List<CCEffectInstance> _effectInstances = new List<CCEffectInstance>();

	private double _timeSincePing;

	private CrowdControlEffectMapping effectMapping;

	public GenericTwitchConnection()
	{
	}

	public GenericTwitchConnection(string id, CrowdControlEffectMapping mapping)
	{
		gameId = id;
		effectMapping = mapping;
	}

	protected virtual bool ShouldPing()
	{
		return true;
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		if (webSocket == null)
		{
			webSocket = new WebSocketClientThreaded();
			WebSocketClientThreaded webSocketClientThreaded = webSocket;
			webSocketClientThreaded.OnReceived = (Action<WebSocketClientThreaded, string>)Delegate.Combine(webSocketClientThreaded.OnReceived, new Action<WebSocketClientThreaded, string>(OnReceived));
			ConnectSocket();
		}
	}

	protected virtual void ConnectSocket()
	{
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		webSocket.Update();
		if (ShouldPing())
		{
			_timeSincePing += delta;
			if (_timeSincePing > 10.0)
			{
				_timeSincePing = 0.0;
				webSocket.Send("{ \"action\": \"ping\" }");
			}
		}
		if (_currentEffectDelay > 0.0)
		{
			_currentEffectDelay -= delta;
			return;
		}
		for (int i = 0; i < _effectInstances.Count; i++)
		{
			if (HandleEffectShouldRemove(_effectInstances[i], delta, out var success))
			{
				_effectInstances.RemoveAt(i--);
				if (success)
				{
					_currentEffectDelay = _effectDelay;
					break;
				}
			}
		}
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		ClearQueuedEffects();
		webSocket.Stop();
	}

	protected virtual void OnReceived(WebSocketClientThreaded socket, string msg)
	{
	}

	private bool HandleEffectShouldRemove(CCEffectInstance effect, double delta, out bool success)
	{
		success = false;
		if (effect.Time > 0.0)
		{
			effect.Time -= delta;
			if (effect.Time > 0.0)
			{
				return false;
			}
		}
		switch (effect.Effect.Trigger(effect.Username))
		{
		case CCEffectResult.SUCCESS:
			FinishEffect(effect.Effect, effect.Payload, "success");
			success = true;
			return true;
		case CCEffectResult.FAILURE:
			FinishEffect(effect.Effect, effect.Payload, "failTemporary");
			return true;
		case CCEffectResult.RETRY:
			effect.RetryCount++;
			if (effect.RetryCount >= effect.Effect.RetryCount)
			{
				FinishEffect(effect.Effect, effect.Payload, "failTemporary");
				return true;
			}
			effect.Time = effect.Effect.RetryDelay;
			return false;
		default:
			return true;
		}
	}

	protected CCEffect GetEffectForId(string id)
	{
		CCGenericEffect[] effects = effectMapping.Effects;
		foreach (CCGenericEffect effect in effects)
		{
			if (effect.Id == id || effect.TricksId == id)
			{
				return effect;
			}
		}
		return null;
	}

	protected void ClearQueuedEffects()
	{
		foreach (CCEffectInstance effect in _effectInstances)
		{
			FinishEffect(effect.Effect, effect.Payload, "failTemporary");
		}
		_effectInstances.Clear();
	}

	protected virtual void FinishEffect(CCEffect effect, Dictionary payload, string status)
	{
	}
}
