using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace YingLong.Service;

internal static class ActionRunner
{
	private const int ErrorCancelled = 1223;

	public static (bool Ok, string Message) Run(string key)
	{
		var (num, item) = CoreLink.Execute(key);
		return num switch
		{
			0 => (Ok: true, Message: item), 
			2 => RunElevated(key), 
			_ => (Ok: false, Message: item), 
		};
	}

	private static (bool Ok, string Message) RunElevated(string key)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "YingLongToolbox.exe");
		if (!File.Exists(text))
		{
			return (Ok: false, Message: "提权执行失败：找不到 YingLongToolbox.exe");
		}
		string text2 = Path.Combine(Path.GetTempPath(), $"yinglong-{Guid.NewGuid():N}.report");
		ProcessStartInfo startInfo = new ProcessStartInfo(text)
		{
			UseShellExecute = true,
			Verb = "runas",
			Arguments = $"--action {key} --report \"{text2}\"",
			WorkingDirectory = AppContext.BaseDirectory
		};
		Process process;
		try
		{
			process = Process.Start(startInfo);
		}
		catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
		{
			return (Ok: false, Message: "已取消管理员权限请求，动作没有执行");
		}
		catch (Exception ex2)
		{
			return (Ok: false, Message: "提权执行失败：" + ex2.Message);
		}
		if (process == null)
		{
			return (Ok: false, Message: "无法启动提权进程");
		}
		using (process)
		{
			try
			{
				process.WaitForExit();
			}
			catch (Exception ex3)
			{
				return (Ok: false, Message: "等待提权进程失败：" + ex3.Message);
			}
		}
		(bool, string)? tuple = TryReadReport(text2);
		if (tuple.HasValue)
		{
			return tuple.Value;
		}
		if (process.ExitCode != 0)
		{
			return (Ok: false, Message: $"操作失败（退出码 {process.ExitCode}）");
		}
		return (Ok: true, Message: "操作已提交");
	}

	private static (bool Ok, string Message)? TryReadReport(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			string text = File.ReadAllText(path, Encoding.UTF8);
			File.Delete(path);
			string[] array = text.Split('\n', 2);
			int num = int.Parse(array[0].Trim());
			string item = ((array.Length > 1) ? array[1].Trim() : "操作已提交");
			return (num == 0, item);
		}
		catch
		{
			return null;
		}
	}
}
