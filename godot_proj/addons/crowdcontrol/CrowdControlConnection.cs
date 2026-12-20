#define INCLUDE_LOGGING
using System;
using System.Text;
using Godot;
using Godot.Collections;

public partial class CrowdControlConnection : GenericTwitchConnection
{
	public Action OnReadyToLogin;

	public Action OnLoggedIn;

	private string connectionId;

	private string token;

	private Dictionary jwtObject;

	private string gameSessionId;

	public bool IsLoggedIn => token.IsNotNullOrEmpty();

	public CrowdControlConnection()
	{
	}

	public CrowdControlConnection(string id, CrowdControlEffectMapping mapping)
		: base(id, mapping)
	{
	}

	public override void _EnterTree()
	{
		base._EnterTree();
		if (webSocket != null)
		{
			WebSocketClientThreaded webSocketClientThreaded = webSocket;
			webSocketClientThreaded.OnConnected = (Action<WebSocketClientThreaded>)Delegate.Combine(webSocketClientThreaded.OnConnected, (Action<WebSocketClientThreaded>)delegate
			{
				webSocket?.Send("{ \"action\": \"whoami\" }");
			});
		}
	}

	protected override void ConnectSocket()
	{
		try
		{
			webSocket?.Start("wss://pubsub.crowdcontrol.live/");
		}
		catch
		{
		}
	}

	protected override void OnReceived(WebSocketClientThreaded socket, string msg)
	{
		try
		{
			if (string.IsNullOrEmpty(msg) || msg == "pong")
			{
				return;
			}
			Dictionary dict = Json.ParseString(msg).AsGodotDictionary();
			if (!dict.TryGetValue("type", out var type))
			{
				return;
			}
			if (type.AsString() == "whoami")
			{
				connectionId = dict["payload"].AsGodotDictionary()["connectionID"].AsString();
				OnReadyToLogin?.Invoke();
			}
			if (type.AsString() == "login-success")
			{
				Dictionary payload = dict["payload"].AsGodotDictionary();
				if (!payload.ContainsKey("token"))
				{
					Log.Error("No token in login success response. Login failed.", null, "C:\\Dev\\pratfall\\Project\\addons\\crowdcontrol\\CrowdControlConnection.cs", 82);
					return;
				}
				token = payload["token"].AsString();
				string jwt = DecodeJWT(token);
				jwtObject = Json.ParseString(jwt).AsGodotDictionary();
				Subscribe();
			}
			if (type.AsString() == "subscription-result")
			{
				OnLoggedIn?.Invoke();
				StartSession();
			}
			if (type.AsString() == "effect-request")
			{
				Dictionary payload2 = dict["payload"].AsGodotDictionary();
				Dictionary effectDict = payload2["effect"].AsGodotDictionary();
				CCEffect effect = GetEffectForId(effectDict["effectID"].AsString());
				if (effect == null || !effect.CanRun())
				{
					FinishEffect(effect, payload2, "failTemporary");
					return;
				}
				string username = payload2["requester"].AsGodotDictionary()["name"].AsString();
				_effectInstances.Add(new CCEffectInstance(effect, payload2, username));
			}
		}
		catch
		{
		}
	}

	public bool LoginWith(string platform)
	{
		try
		{
			if (!connectionId.IsNotNullOrEmpty())
			{
				return false;
			}
			OS.ShellOpen("https://auth.crowdcontrol.live/?platform=" + platform + "&connectionID=" + connectionId);
		}
		catch
		{
		}
		return true;
	}

	private void Subscribe()
	{
		try
		{
			string ccuid = jwtObject["ccUID"].AsString();
			string json = $"{{\n  \"action\": \"subscribe\",\n  \"data\": {{\n    \"token\": \"{token}\",\n    \"topics\": [\n      \"pub/{ccuid}\"\n    ]\n  }}\n}}";
			webSocket?.Send(json);
		}
		catch
		{
		}
	}

	public void StartSession()
	{
		try
		{
			string json = "{\n  \"gamePackID\": \"" + gameId + "\",\n  \"effectReportArgs\": []\n}";
			string url = "https://openapi.crowdcontrol.live/game-session/start";
			DoHttpRequest(url, json, delegate(Dictionary dict)
			{
				gameSessionId = dict["gameSessionID"].AsString();
			});
		}
		catch
		{
		}
	}

	public void StopSession()
	{
		try
		{
			ClearQueuedEffects();
			string json = "{\n  \"gameSessionID\": \"" + gameSessionId + "\"\n}";
			string url = "https://openapi.crowdcontrol.live/game-session/stop";
			DoHttpRequest(url, json, delegate
			{
			});
		}
		catch
		{
		}
	}

	private void DoHttpRequest(string url, string json, Action<Dictionary> callback)
	{
		try
		{
			if (this.IsValid())
			{
				HttpRequest request = new HttpRequest();
				AddChild(request, forceReadableName: false, InternalMode.Disabled);
				request.RequestCompleted += delegate(long result, long responseCode, string[] strings, byte[] body)
				{
					string text = Encoding.UTF8.GetString(body);
					GD.Print("Response Code: ", responseCode);
					GD.Print("Response Body: ", text);
					Dictionary obj2 = Json.ParseString(text).AsGodotDictionary();
					callback(obj2);
				};
				string[] headers = new string[3]
				{
					"Authorization: cc-auth-token " + token,
					"User-Agent: CrowdControlNet/1.0",
					"Content-Type: application/json"
				};
				Error err = request.Request(url, headers, HttpClient.Method.Post, json);
				if (err != Error.Ok)
				{
					GD.PrintErr("Failed to send request: ", err);
					RemoveChild(request);
				}
			}
		}
		catch
		{
		}
	}

	private string DecodeJWT(string input)
	{
		string payload = input.Split(".")[1];
		payload = payload.Replace('_', '/').Replace('-', '+');
		switch (payload.Length % 4)
		{
		case 2:
			payload += "==";
			break;
		case 3:
			payload += "=";
			break;
		}
		byte[] bytes = Convert.FromBase64String(payload);
		return Encoding.UTF8.GetString(bytes);
	}

	protected override void FinishEffect(CCEffect effect, Dictionary payload, string status)
	{
		try
		{
			string eventRequestId = payload["requestID"].AsString();
			string request = $"{{\"action\":\"rpc\",\"data\":{{\n  \"token\": \"{token}\",\n  \"call\": {{\n    \"type\": \"call\",\n    \"id\": \"{Guid.NewGuid().ToString()}\",\n    \"method\": \"effectResponse\",\n    \"args\": [{{\n  \"id\": \"{Guid.NewGuid().ToString()}\",\n  \"request\": \"{eventRequestId}\",\n  \"status\": \"{status}\",\n  \"message\": \"\",\n  \"stamp\": {(long)Time.GetUnixTimeFromSystem()}\n}}]\n  }}\n}}}}";
			webSocket.Send(request);
		}
		catch
		{
		}
	}
}
