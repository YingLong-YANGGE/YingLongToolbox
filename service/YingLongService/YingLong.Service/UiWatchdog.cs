using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace YingLong.Service;

internal static class UiWatchdog
{
	private const int MaxRestarts = 3;

	private static readonly TimeSpan Window = TimeSpan.FromMinutes(3L);

	private static readonly object Gate = new object();

	private static readonly List<DateTime> Restarts = new List<DateTime>();

	private static int _uiPid;

	private static volatile bool _stopping;

	public static void Attach(int pid)
	{
		if (pid > 0)
		{
			_uiPid = pid;
			Log.Write($"看护 UI 进程 {pid}");
		}
	}

	public static void Stop()
	{
		_stopping = true;
	}

	public static void Start()
	{
		Thread thread = new Thread(Loop);
		thread.IsBackground = true;
		thread.Name = "yl-ui-watchdog";
		thread.Start();
	}

	private static void Loop()
	{
		while (!_stopping)
		{
			Thread.Sleep(700);
			int uiPid = _uiPid;
			if (uiPid > 0 && !IsAlive(uiPid))
			{
				Log.Write($"UI 进程 {uiPid} 已消失");
				_uiPid = 0;
				Countdown.Cancel("界面进程意外退出，倒计时已作废");
				if (!AllowRestart())
				{
					Log.Write("短时间内重启过于频繁，停止自动拉起 UI");
				}
				else
				{
					RestartUi();
				}
			}
		}
	}

	private static bool IsAlive(int pid)
	{
		try
		{
			using Process process = Process.GetProcessById(pid);
			return !process.HasExited;
		}
		catch
		{
			return false;
		}
	}

	private static bool AllowRestart()
	{
		lock (Gate)
		{
			DateTime now = DateTime.UtcNow;
			Restarts.RemoveAll((DateTime t) => now - t > Window);
			if (Restarts.Count >= 3)
			{
				return false;
			}
			Restarts.Add(now);
			return true;
		}
	}

	private static void RestartUi()
	{
		string text = Path.Combine(AppContext.BaseDirectory, "YingLongToolbox.exe");
		if (!File.Exists(text))
		{
			Log.Write("找不到 UI 可执行文件：" + text);
			return;
		}
		try
		{
			Thread.Sleep(1200);
			Process process = Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = false,
				WorkingDirectory = AppContext.BaseDirectory,
				Arguments = "--restored"
			});
			if (process != null)
			{
				Attach(process.Id);
				Log.Write($"已重新拉起 UI，pid={process.Id}");
			}
		}
		catch (Exception ex)
		{
			Log.Write("重新拉起 UI 失败：" + ex.Message);
		}
	}
}
