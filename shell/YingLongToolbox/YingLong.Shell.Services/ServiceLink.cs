using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace YingLong.Shell.Services;

internal static class ServiceLink
{
	private const string PipeName = "YingLongService.v1";

	private const string ServiceExe = "YingLongService.exe";

	private static readonly object Gate = new object();

	private static NamedPipeClientStream? _pipe;

	private static StreamReader? _reader;

	private static StreamWriter? _writer;

	public static bool IsConnected
	{
		get
		{
			lock (Gate)
			{
				return _pipe?.IsConnected ?? false;
			}
		}
	}

	public static bool ServicePresent => File.Exists(Path.Combine(AppContext.BaseDirectory, "YingLongService.exe"));

	public static bool EnsureStarted(out string error)
	{
		error = string.Empty;
		if (TryConnect(400))
		{
			Hello();
			return true;
		}
		if (!SpawnService())
		{
			error = "找不到或无法启动功能层 YingLongService.exe";
			return false;
		}
		for (int i = 0; i < 24; i++)
		{
			Thread.Sleep(125);
			if (TryConnect(300))
			{
				Hello();
				return true;
			}
		}
		error = "功能层已启动但没有连上管道";
		return false;
	}

	private static bool SpawnService()
	{
		string text = Path.Combine(AppContext.BaseDirectory, "YingLongService.exe");
		if (!File.Exists(text))
		{
			return false;
		}
		try
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = false,
				CreateNoWindow = true,
				WorkingDirectory = AppContext.BaseDirectory,
				Arguments = $"--ui-pid {Environment.ProcessId}"
			});
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryConnect(int timeoutMs)
	{
		lock (Gate)
		{
			NamedPipeClientStream pipe = _pipe;
			if (pipe != null && pipe.IsConnected)
			{
				return true;
			}
			DisposeNoLock();
			try
			{
				NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", "YingLongService.v1", PipeDirection.InOut, PipeOptions.None);
				namedPipeClientStream.Connect(timeoutMs);
				_pipe = namedPipeClientStream;
				_reader = new StreamReader(namedPipeClientStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: false, 4096, leaveOpen: true);
				_writer = new StreamWriter(namedPipeClientStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 4096, leaveOpen: true)
				{
					AutoFlush = true
				};
				return true;
			}
			catch
			{
				DisposeNoLock();
				return false;
			}
		}
	}

	private static void Hello()
	{
		Call(new Dictionary<string, object>
		{
			["cmd"] = "hello",
			["pid"] = Environment.ProcessId
		}, 600);
	}

	public static JsonElement? Call(Dictionary<string, object?> request, int timeoutMs = 20000)
	{
		lock (Gate)
		{
			for (int i = 0; i < 2; i++)
			{
				NamedPipeClientStream pipe = _pipe;
				if ((pipe == null || !pipe.IsConnected) && !TryConnect(500))
				{
					return null;
				}
				try
				{
					_writer.WriteLine(JsonSerializer.Serialize(request));
					string text = _reader.ReadLine();
					if (text == null)
					{
						DisposeNoLock();
						continue;
					}
					using JsonDocument jsonDocument = JsonDocument.Parse(text);
					return jsonDocument.RootElement.Clone();
				}
				catch
				{
					DisposeNoLock();
				}
			}
			return null;
		}
	}

	public static string? Message(JsonElement? response)
	{
		if (!response.HasValue || !response.GetValueOrDefault().TryGetProperty("message", out var value))
		{
			return null;
		}
		return value.GetString();
	}

	public static bool IsOk(JsonElement? response)
	{
		if (response.HasValue && response.GetValueOrDefault().TryGetProperty("ok", out var value))
		{
			return value.ValueKind == JsonValueKind.True;
		}
		return false;
	}

	public static NativeResult? Execute(string key)
	{
		JsonElement? response = Call(new Dictionary<string, object>
		{
			["cmd"] = "action",
			["key"] = key
		}, 60000);
		if (!response.HasValue)
		{
			return null;
		}
		bool flag = IsOk(response.Value);
		string message = Message(response) ?? (flag ? "操作已提交" : "操作失败");
		return new NativeResult((!flag) ? NativeStatus.Error : NativeStatus.Ok, message);
	}

	public static bool StartCountdown(string key, int seconds)
	{
		return IsOk(Call(new Dictionary<string, object>
		{
			["cmd"] = "cd.start",
			["key"] = key,
			["seconds"] = seconds
		}, 2000));
	}

	public static CountdownSnapshot ReadCountdown()
	{
		JsonElement? jsonElement = Call(new Dictionary<string, object> { ["cmd"] = "cd.state" }, 1500);
		if (jsonElement.HasValue)
		{
			JsonElement valueOrDefault = jsonElement.GetValueOrDefault();
			if (IsOk(valueOrDefault))
			{
				JsonElement value;
				JsonElement value2;
				JsonElement value3;
				int value4;
				JsonElement value5;
				int value6;
				JsonElement value7;
				JsonElement value8;
				JsonElement value9;
				return new CountdownSnapshot(valueOrDefault.TryGetProperty("active", out value) && value.ValueKind == JsonValueKind.True, valueOrDefault.TryGetProperty("key", out value2) ? (value2.GetString() ?? string.Empty) : string.Empty, (valueOrDefault.TryGetProperty("remaining", out value3) && value3.TryGetInt32(out value4)) ? value4 : 0, (valueOrDefault.TryGetProperty("total", out value5) && value5.TryGetInt32(out value6)) ? value6 : 0, valueOrDefault.TryGetProperty("state", out value7) ? (value7.GetString() ?? "idle") : "idle", (valueOrDefault.TryGetProperty("state", out value8) && valueOrDefault.TryGetProperty("message", out value9)) ? (value9.GetString() ?? string.Empty) : string.Empty, Reachable: true);
			}
		}
		return CountdownSnapshot.Offline;
	}

	public static void CancelCountdown()
	{
		Call(new Dictionary<string, object> { ["cmd"] = "cd.cancel" }, 1500);
	}

	public static MaintenanceReport? RunMaintenance()
	{
		JsonElement? jsonElement = Call(new Dictionary<string, object> { ["cmd"] = "maint.run" }, 180000);
		JsonElement element;
		if (jsonElement.HasValue)
		{
			element = jsonElement.GetValueOrDefault();
			return new MaintenanceReport(IsOk(element), flag("flushDns"), flag("repairIcons"), text("lastUtc"), Message(element) ?? string.Empty);
		}
		return null;
		bool flag(string name)
		{
			if (element.TryGetProperty(name, out var value))
			{
				return value.ValueKind == JsonValueKind.True;
			}
			return false;
		}
		string text(string name)
		{
			if (!element.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
			{
				return string.Empty;
			}
			return value.GetString() ?? string.Empty;
		}
	}

	public static void ExecuteCountdownNow()
	{
		Call(new Dictionary<string, object> { ["cmd"] = "cd.exec" }, 1500);
	}

	public static NativeResult? SetPowerScheme(string guid)
	{
		JsonElement? response = Call(new Dictionary<string, object>
		{
			["cmd"] = "power.set-scheme",
			["guid"] = guid
		}, 8000);
		if (!response.HasValue)
		{
			return null;
		}
		bool flag = IsOk(response.Value);
		return new NativeResult((!flag) ? NativeStatus.Error : NativeStatus.Ok, Message(response) ?? (flag ? "电源方案已切换" : "切换电源方案失败"));
	}

	public static NativeResult? SetPowerTimeouts(uint acVideo, uint dcVideo, uint acSleep, uint dcSleep)
	{
		JsonElement? response = Call(new Dictionary<string, object>
		{
			["cmd"] = "power.set-timeouts",
			["acVideo"] = acVideo,
			["dcVideo"] = dcVideo,
			["acSleep"] = acSleep,
			["dcSleep"] = dcSleep
		}, 8000);
		if (!response.HasValue)
		{
			return null;
		}
		bool flag = IsOk(response.Value);
		return new NativeResult((!flag) ? NativeStatus.Error : NativeStatus.Ok, Message(response) ?? (flag ? "电源超时已更新" : "写入电源超时失败"));
	}

	public static void Goodbye()
	{
		Call(new Dictionary<string, object>
		{
			["cmd"] = "bye",
			["quit"] = true
		}, 1500);
	}

	private static void DisposeNoLock()
	{
		try
		{
			_writer?.Dispose();
		}
		catch
		{
		}
		try
		{
			_reader?.Dispose();
		}
		catch
		{
		}
		try
		{
			_pipe?.Dispose();
		}
		catch
		{
		}
		_writer = null;
		_reader = null;
		_pipe = null;
	}
}
