using System;
using Godot;

public static class NetworkCheck
{
	private static bool _isChecking;

	public static NetworkOnlineStatus Status { get; private set; }

	public static void StartOnlineCheck(Action<bool> onComplete = null)
	{
		if (!_isChecking)
		{
			_isChecking = true;
			HttpRequest request = new HttpRequest();
			Game.RootNode.AddChild(request, forceReadableName: false, Node.InternalMode.Disabled);
			request.RequestCompleted += delegate(long result, long code, string[] headers, byte[] body)
			{
				_isChecking = false;
				bool flag = code == 200 || code == 204;
				Status = (flag ? NetworkOnlineStatus.Online : NetworkOnlineStatus.Offline);
				Log.Always($"NetworkCheck: {Status}", Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\helper\\NetworkCheck.cs", 36);
				onComplete?.Invoke(flag);
				request.QueueFree();
			};
			request.Request("http://www.msftconnecttest.com/connecttest.txt", null, HttpClient.Method.Get);
		}
	}
}
