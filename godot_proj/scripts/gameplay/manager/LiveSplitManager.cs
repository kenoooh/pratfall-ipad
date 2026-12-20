using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using Godot;

[GlobalClass]
public partial class LiveSplitManager : Node, ILifecycleHandler
{
	public static LiveSplitManager Instance;

	private const string ServerName = ".";

	private const string PipeName = "LiveSplit";

	private const string ResetCmd = "reset";

	private const string StartTimerCmd = "starttimer";

	private const string SplitCmd = "split";

	private NamedPipeClientStream _client;

	private StreamWriter _writer;

	public bool IsConnectedAndEnabled
	{
		get
		{
			if (_writer != null && _client != null)
			{
				return _client.IsConnected;
			}
			return false;
		}
	}

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void Connect()
	{
		if (IsConnectedAndEnabled)
		{
			Disconnect();
		}
		try
		{
			_client = new NamedPipeClientStream(".", "LiveSplit", PipeDirection.InOut);
			_client.Connect(5000);
			if (_client.IsConnected)
			{
				_writer = new StreamWriter(_client);
			}
		}
		catch
		{
			Disconnect();
		}
	}

	public void Disconnect()
	{
		if (_writer != null)
		{
			try
			{
				_writer.Close();
			}
			catch
			{
			}
		}
		if (_client != null && _client.IsConnected)
		{
			try
			{
				_client.Close();
			}
			catch
			{
			}
		}
	}

	public void OnDestroy()
	{
		Disconnect();
	}

	public void StartTimer()
	{
		if (IsConnectedAndEnabled)
		{
			try
			{
				_writer.WriteLine("reset");
				_writer.WriteLine("starttimer");
				_writer.Flush();
			}
			catch
			{
			}
		}
	}

	public void Split(string name)
	{
		if (IsConnectedAndEnabled)
		{
			try
			{
				_writer.WriteLine("setcurrentsplitname " + name);
				_writer.WriteLine("split");
				_writer.Flush();
			}
			catch
			{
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
