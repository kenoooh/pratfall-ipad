using System.Collections.Generic;
using Godot;
using Godot.Collections;

public partial class ChaosTricksConnection : GenericTwitchConnection
{
	public bool IsConnected()
	{
		if (webSocket != null)
		{
			return webSocket.IsConnected;
		}
		return false;
	}

	public ChaosTricksConnection()
	{
	}

	public ChaosTricksConnection(string id, CrowdControlEffectMapping mapping)
		: base(id, mapping)
	{
	}

	protected override void ConnectSocket()
	{
		webSocket.Start("ws://127.0.0.1:13715/chaostricks_" + gameId);
	}

	protected override void OnReceived(WebSocketClientThreaded socket, string msg)
	{
		Dictionary dict = Json.ParseString(msg).AsGodotDictionary();
		if (!dict.TryGetValue("type", out var type) || !(type.AsString() == "event"))
		{
			return;
		}
		string data = dict["data"].AsString();
		System.Collections.Generic.Dictionary<string, string> parsed = ParseData(data);
		if (parsed.ContainsKey("EventID") && parsed.ContainsKey("UserName"))
		{
			string effectId = parsed["EventID"];
			if (effectId == "spawn_random_animal")
			{
				effectId = "bonk";
			}
			CCEffect effect = GetEffectForId(effectId);
			string username = parsed["UserName"];
			if (effect != null && effect.CanRun())
			{
				_effectInstances.Add(new CCEffectInstance(effect, new Dictionary(), username));
			}
		}
	}

	private System.Collections.Generic.Dictionary<string, string> ParseData(string data)
	{
		string[] array = data.Split('&');
		System.Collections.Generic.Dictionary<string, string> parsed = new System.Collections.Generic.Dictionary<string, string>();
		string[] array2 = array;
		foreach (string term in array2)
		{
			if (term.Contains("="))
			{
				string[] pair = term.Split('=');
				parsed[pair[0]] = pair[1];
			}
			else
			{
				parsed[term] = "";
			}
		}
		return parsed;
	}
}
