using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YingLong.Service;

internal static class Program
{
	private const string PipeName = "YingLongService.v1";

	private const string MutexName = "Local\\YingLongService.Single";

	private static int Main(string[] args)
	{
		bool createdNew;
		using (new Mutex(initiallyOwned: true, "Local\\YingLongService.Single", out createdNew))
		{
			if (!createdNew)
			{
				Log.Write("功能层已在运行，本次实例直接退出");
				return 0;
			}
			int num = 0;
			for (int i = 0; i < args.Length - 1; i++)
			{
				if (string.Equals(args[i], "--ui-pid", StringComparison.OrdinalIgnoreCase) && int.TryParse(args[i + 1], out var result))
				{
					num = result;
				}
			}
			Log.Write($"功能层启动 pid={Environment.ProcessId} ui={num}");
			if (num > 0)
			{
				UiWatchdog.Attach(num);
			}
			UiWatchdog.Start();
			Maintenance.Start();
			RunPipeLoop();
			Maintenance.Stop();
			UiWatchdog.Stop();
			return 0;
		}
	}

	private static void RunPipeLoop()
	{
		while (true)
		{
			NamedPipeServerStream server;
			try
			{
				server = new NamedPipeServerStream("YingLongService.v1", PipeDirection.InOut, -1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
			}
			catch (Exception ex)
			{
				Log.Write("创建管道失败：" + ex.Message);
				break;
			}
			try
			{
				server.WaitForConnection();
			}
			catch (Exception ex2)
			{
				Log.Write("等待连接失败：" + ex2.Message);
				server.Dispose();
				continue;
			}
			Task.Run(() => ServeAsync(server));
		}
	}

	private static async Task ServeAsync(NamedPipeServerStream server)
	{
		using (server)
		{
			using StreamReader reader = new StreamReader(server, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: false, 4096, leaveOpen: true);
			using StreamWriter writer = new StreamWriter(server, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 4096, leaveOpen: true)
			{
				AutoFlush = true
			};
			_ = 1;
			try
			{
				while (server.IsConnected)
				{
					string text = await reader.ReadLineAsync();
					if (text == null)
					{
						break;
					}
					if (text.Length != 0)
					{
						string value = Handle(text, out var quit);
						await writer.WriteLineAsync(value);
						if (quit)
						{
							Log.Write("收到退出指令，功能层结束");
							UiWatchdog.Stop();
							Environment.Exit(0);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Write("管道会话异常：" + ex.Message);
			}
		}
	}

	private static string Handle(string json, out bool quit)
	{
		quit = false;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement root = jsonDocument.RootElement;
			string text = (root.TryGetProperty("cmd", out var value2) ? (value2.GetString() ?? string.Empty) : string.Empty);
			switch (text)
			{
			case "ping":
				return Ok();
			case "hello":
			{
				if (root.TryGetProperty("pid", out var value10) && value10.TryGetInt32(out var value11))
				{
					UiWatchdog.Attach(value11);
				}
				return Ok();
			}
			case "action":
			{
				string text3 = (root.TryGetProperty("key", out var value5) ? (value5.GetString() ?? string.Empty) : string.Empty);
				if (text3.Length == 0)
				{
					return Fail("缺少动作名");
				}
				Log.Write("界面请求执行动作：" + text3);
				var (flag, text4) = ActionRunner.Run(text3);
				Log.Write("动作结果：" + (flag ? "成功" : "失败") + " · " + text4);
				return flag ? Ok(("message", text4)) : Fail(text4);
			}
			case "cd.start":
			{
				string text7 = (root.TryGetProperty("key", out var value7) ? (value7.GetString() ?? string.Empty) : string.Empty);
				int num7 = ((root.TryGetProperty("seconds", out var value8) && value8.TryGetInt32(out var value9)) ? value9 : 0);
				if (text7.Length == 0 || num7 <= 0)
				{
					return Fail("倒计时参数不完整");
				}
				Countdown.Start(text7, num7);
				return Ok();
			}
			case "cd.state":
			{
				(bool, string, int, int, string, string) tuple2 = Countdown.Snapshot();
				return JsonSerializer.Serialize(new Dictionary<string, object>
				{
					["ok"] = true,
					["active"] = tuple2.Item1,
					["key"] = tuple2.Item2,
					["remaining"] = tuple2.Item3,
					["total"] = tuple2.Item4,
					["state"] = tuple2.Item5,
					["message"] = tuple2.Item6
				});
			}
			case "cd.cancel":
				Countdown.Cancel("界面取消了倒计时");
				return Ok();
			case "cd.exec":
				Countdown.ExecuteNow();
				return Ok();
			case "maint.run":
			{
				Log.Write("界面请求立即维护");
				Maintenance.Outcome outcome = Maintenance.RunNow();
				return JsonSerializer.Serialize(new Dictionary<string, object>
				{
					["ok"] = outcome.Ok,
					["flushDns"] = outcome.FlushDns,
					["repairIcons"] = outcome.RepairIcons,
					["lastUtc"] = outcome.LastUtc,
					["message"] = outcome.Message
				});
			}
			case "maint.state":
			{
				Maintenance.Spec spec = Maintenance.ReadSpec();
				return JsonSerializer.Serialize(new Dictionary<string, object>
				{
					["ok"] = true,
					["enabled"] = spec?.Enabled ?? false,
					["days"] = spec?.Days ?? 0,
					["flushDns"] = spec?.FlushDns ?? false,
					["repairIcons"] = spec?.RepairIcons ?? false,
					["last"] = ((!(spec?.Last).HasValue) ? "" : spec.Last.Value.ToString("o"))
				});
			}
			case "battery.state":
			{
				BatteryInfo batteryInfo = CoreLink.ReadBattery();
				if ((object)batteryInfo == null)
				{
					return Fail("读不到电池信息");
				}
				return Ok(("present", batteryInfo.Present), ("percent", batteryInfo.Percent), ("acOnline", batteryInfo.AcOnline), ("charging", batteryInfo.Charging), ("designed", batteryInfo.DesignedMwh), ("full", batteryInfo.FullMwh), ("remain", batteryInfo.RemainMwh), ("cycles", batteryInfo.CycleCount));
			}
			case "power.list":
			{
				string value4 = CoreLink.ListPowerSchemes();
				return JsonSerializer.Serialize(new Dictionary<string, object>
				{
					["ok"] = true,
					["schemes"] = value4
				});
			}
			case "power.state":
				var (num, num2, num3, num4) = CoreLink.ReadTimeouts();
				return Ok(("acVideo", num), ("dcVideo", num2), ("acSleep", num3), ("dcSleep", num4));
			case "power.set-scheme":
			{
				string text5 = (root.TryGetProperty("guid", out var value6) ? (value6.GetString() ?? string.Empty) : string.Empty);
				Log.Write("界面请求切换电源方案：" + text5);
				var (num6, text6) = CoreLink.SetActiveScheme(text5);
				return (num6 == 0) ? Ok(("message", text6)) : Fail(text6);
			}
			case "power.set-timeouts":
				Log.Write("界面请求写入电源超时");
				var (num5, text2) = CoreLink.SetTimeouts(value("acVideo"), value("dcVideo"), value("acSleep"), value("dcSleep"));
				return (num5 == 0) ? Ok(("message", text2)) : Fail(text2);
			case "bye":
			{
				quit = root.TryGetProperty("quit", out var value3) && value3.GetBoolean();
				Countdown.Cancel("程序退出，倒计时已作废");
				return Ok();
			}
			default:
				return Fail("未知指令：" + text);
			}
			uint value(string name)
			{
				if (!root.TryGetProperty(name, out var value12) || !value12.TryGetUInt32(out var value13))
				{
					return uint.MaxValue;
				}
				return value13;
			}
		}
		catch (Exception ex)
		{
			Log.Write("处理指令失败：" + ex.Message);
			return Fail("指令解析失败：" + ex.Message);
		}
	}

	private static string Ok(params (string Key, object? Value)[] pairs)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object> { ["ok"] = true };
		for (int i = 0; i < pairs.Length; i++)
		{
			(string Key, object? Value) tuple = pairs[i];
			string item = tuple.Key;
			object item2 = tuple.Value;
			dictionary[item] = item2;
		}
		return JsonSerializer.Serialize(dictionary);
	}

	private static string Fail(string message)
	{
		return JsonSerializer.Serialize(new Dictionary<string, object>
		{
			["ok"] = false,
			["message"] = message
		});
	}
}
